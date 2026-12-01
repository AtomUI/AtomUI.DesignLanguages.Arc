using System.Runtime.InteropServices;
using Avalonia.Media;
using Avalonia.Threading;

namespace ThemeArcGallery.Desktop;

internal sealed partial class MacScreenColorSampler : IGalleryScreenColorSampler
{
    private const string ObjC = "/usr/lib/libobjc.A.dylib";
    private const int GlobalBlock = 1 << 28;
    private const int BlockWithSignature = 1 << 30;
    private static readonly SamplerCallback s_completed = Complete;
    private static readonly Lazy<nint> s_callbackBlock = new(CreateCallbackBlock);
    private static Request? s_request;

    public Task<Color?> PickAsync(CancellationToken cancellationToken)
    {
        Dispatcher.UIThread.VerifyAccess();
        cancellationToken.ThrowIfCancellationRequested();
        var type = GetClass("NSColorSampler");
        if (s_request is not null || type == 0)
        {
            return Task.FromResult<Color?>(null);
        }

        var callback = s_callbackBlock.Value;
        var sampler = Send(Send(type, Selector("alloc")), Selector("init"));
        if (sampler == 0)
        {
            return Task.FromResult<Color?>(null);
        }

        var request = new Request(sampler);
        s_request = request;
        try
        {
            SendArgument(sampler, Selector("showSamplerWithSelectionHandler:"), callback);
        }
        catch
        {
            s_request = null;
            Release(sampler, Selector("release"));
            throw;
        }
        return request.Result.Task.WaitAsync(cancellationToken);
    }

    private static void Complete(nint block, nint nativeColor)
    {
        if (s_request is not { } request)
        {
            return;
        }
        s_request = null;
        try
        {
            var space = Send(GetClass("NSColorSpace"), Selector("sRGBColorSpace"));
            var rgb = nativeColor == 0 ? 0 : SendObjectArgument(nativeColor, Selector("colorUsingColorSpace:"), space);
            request.Result.TrySetResult(rgb == 0 ? null : Color.FromArgb(
                Component(rgb, "alphaComponent"), Component(rgb, "redComponent"),
                Component(rgb, "greenComponent"), Component(rgb, "blueComponent")));
        }
        catch (Exception error)
        {
            request.Result.TrySetException(error);
        }
        finally
        {
            Dispatcher.UIThread.Post(() => Release(request.Sampler, Selector("release")));
        }
    }

    private static byte Component(nint color, string selector) =>
        (byte)Math.Round(Math.Clamp(SendFloat(color, Selector(selector)), 0, 1) * 255);

    private static nint CreateCallbackBlock()
    {
        // The callback is a process-wide global block with no captures. AppKit may keep its copied reference.
        var runtime = NativeLibrary.Load("/usr/lib/libSystem.B.dylib");
        var descriptor = Marshal.AllocHGlobal(Marshal.SizeOf<BlockDescriptor>());
        Marshal.StructureToPtr(new BlockDescriptor
        {
            Reserved = 0,
            Size = (nuint)Marshal.SizeOf<BlockLiteral>(),
            Signature = Marshal.StringToHGlobalAnsi("v16@?0@8")
        }, descriptor, false);

        var block = Marshal.AllocHGlobal(Marshal.SizeOf<BlockLiteral>());
        Marshal.StructureToPtr(new BlockLiteral
        {
            Isa = NativeLibrary.GetExport(runtime, "_NSConcreteGlobalBlock"),
            Flags = GlobalBlock | BlockWithSignature,
            Reserved = 0,
            Invoke = Marshal.GetFunctionPointerForDelegate(s_completed),
            Descriptor = descriptor
        }, block, false);
        return block;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void SamplerCallback(nint block, nint color);

    [StructLayout(LayoutKind.Sequential)]
    private struct BlockLiteral
    {
        internal nint Isa;
        internal int Flags;
        internal int Reserved;
        internal nint Invoke;
        internal nint Descriptor;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BlockDescriptor
    {
        internal nuint Reserved;
        internal nuint Size;
        internal nint Signature;
    }

    private sealed record Request(nint Sampler)
    {
        internal TaskCompletionSource<Color?> Result { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    [LibraryImport(ObjC, EntryPoint = "objc_getClass", StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint GetClass(string name);

    [LibraryImport(ObjC, EntryPoint = "sel_registerName", StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint Selector(string name);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial nint Send(nint receiver, nint selector);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial nint SendObjectArgument(nint receiver, nint selector, nint argument);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial double SendFloat(nint receiver, nint selector);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial void SendArgument(nint receiver, nint selector, nint argument);

    [LibraryImport(ObjC, EntryPoint = "objc_msgSend")]
    private static partial void Release(nint receiver, nint selector);
}
