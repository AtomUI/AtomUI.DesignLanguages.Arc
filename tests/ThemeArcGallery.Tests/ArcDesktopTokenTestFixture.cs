using System.Reflection;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Xunit;

namespace ThemeArcGallery.Tests;

internal static class ArcDesktopTokenTestFixture
{
    private static readonly Assembly DesktopValues = Assembly.Load("AtomUI.Desktop.Controls.Themes.Arc");

    internal static Type FindRule(Type tokenType)
    {
        var contract = typeof(IControlTokenRule<,>).MakeGenericType(typeof(ArcToken), tokenType);
        return Assert.Single(DesktopValues.GetTypes(), type => !type.IsAbstract && contract.IsAssignableFrom(type));
    }

    internal static T Evaluate<T>(in TokenEvaluationContext<ArcToken> context, DesignToken global)
        where T : AbstractControlDesignToken, new()
    {
        var rule = Assert.IsAssignableFrom<IControlTokenRule<ArcToken, T>>(Activator.CreateInstance(FindRule(typeof(T))));
        var own = new T();
        rule.Apply(in context, new ControlTokenTarget<T>(own, global));
        return own;
    }
}
