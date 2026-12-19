# HeyHomeworks 开发契约

本文件是本仓库的硬性约定。改代码前先读，违反其中任一条的改动视为未完成。

## 技术栈

- Avalonia 12.x（当前 12.2.2），`net10.0`，单项目 `HeyHomeworks.csproj`。
- MVVM 只使用 `CommunityToolkit.Mvvm`；禁止 ReactiveUI / Avalonia.ReactiveUI。
- 不引入 DI 容器、导航框架、多项目分层，除非需求明确要求。

## MVVM

- `Views/`：只写 AXAML 与必要的 `InitializeComponent()`；禁止业务逻辑、禁止事件处理器（`Click=` 等一律不写）。
- 交互一律通过数据绑定和 `ICommand`（`[RelayCommand]`）完成。
- `ViewModels/`：继承 `ObservableObject`，使用 `[ObservableProperty]` / `[RelayCommand]` 源生成器。
- ViewModel 不引用任何 Avalonia UI 类型，保持可单测。
- 服务依赖通过构造函数注入，在 `App.axaml.cs` 手动组装；禁止反射式服务定位和 `Activator.CreateInstance` 解析 View/ViewModel。

## AOT（Native AOT）

- 可执行项目保持 `PublishAot=true`；库项目必须设置 `IsAotCompatible=true`。
- 全局开启编译绑定（`AvaloniaUseCompiledBindingsByDefault=true`）：
  - 每个 View 根元素和每个 `DataTemplate` 必须声明 `x:DataType`；
  - 只用 `{Binding}` / `{CompiledBinding}`；禁止 `{ReflectionBinding}` 和 `x:CompileBindings="False"`。
- 禁止运行期加载 XAML（动态 `AvaloniaXamlLoader.Load`、`AvaloniaRuntimeXamlLoader`、外部 XAML 文件）。
- 资源优先 `StaticResource`；`DynamicResource` 仅用于主题切换等运行时变化的值。
- 禁止反射驱动逻辑：`Type.GetType`、`Activator.CreateInstance`、`dynamic`、按类型名解析 ViewModel/View。
- 需要序列化时使用 `System.Text.Json` 源生成（`JsonSerializerContext`），禁止反射序列化。
- 新依赖必须通过 Native AOT 发布验证；不兼容 AOT 的第三方控件/库不得引入。
- `IL2xxx`、`IL3xxx` 裁剪/AOT 警告按错误处理，发布输出必须零警告。
- UI 线程外更新绑定属性必须经 `Dispatcher.UIThread` 调度。

## 平台与验证

- 目标 RID：`win-x64`、`linux-x64`、`osx-x64`、`osx-arm64`。
- 每次改动至少通过：

```powershell
dotnet build
dotnet publish -c Release -r win-x64
```

- 本机只验证 `win-x64` AOT 发布；其余 RID 在对应平台验证。
- 新增非平凡逻辑（分支、循环、解析、涉及数据/安全）需补一个小测试或断言自检。
