# Arc 项目研发约定

新增或修复本项目控件时，必须使用 `atomui-control-development-guidelines` Skill 开展基线检查和交付复检。未执行 Skill 检查、检查失败或缺少适用的人工复核和运行证据，验收不通过。检查范围、执行命令和验收标准见 [控件研发规范](docs/engineering/control-development.md)。

控件包负责控件契约、实现、Own Token 声明和默认模板。所有 `IControlTokenRule` 实现由对应语言的取值包提供或经已登记的基语言继承，通用取值和跨语言回退同样适用。
