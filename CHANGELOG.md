# Changelog

## 0.2.0 — First Floating Editor

- Reuse the F8 binding for an in-game UIState with scrollable configuration and setting lists.
- Edit booleans, non-flags enums and explicitly ranged int/float/double fields using official clone and SaveChanges APIs.
- Throttle slider saves to 200 ms per active drag and submit the final changed value on mouse release.
- Respect the existing reload/custom UI filters; exclude multiplayer server configs and unsupported numeric metadata.
- Add bilingual interface and root Git ignore rules. v0.1.0 acceptance passed; v0.2.0 compile/runtime tests pending.

### 中文

- F8 呼出非暂停式浮动设置窗口，支持滚动配置列表和设置列表。
- 支持开关、普通枚举和显式范围数值；通过官方克隆与保存接口修改。
- 滑块拖动每 200ms 限频保存，松开提交最终值。
- 保留重载筛选、自定义控件筛选及联机服务端限制。
- 增加双语界面和 Git 排除规则。v0.1.0 已通过验收，v0.2.0 待测试。

## 0.1.0 — Development Scaffold

- Initial client-side project structure and bilingual metadata.
- Read-only registered-config discovery and conservative candidate filtering.
- Rebindable F8 diagnostic scan; no configuration writes or editing UI.
- Compilation and all ten discovery acceptance checks passed (maintainer report).

### 中文

- 初始化客户端项目结构及双语资源。
- 实现只读配置发现及保守候选筛选。
- F8 诊断扫描，不修改配置，暂未实现编辑窗口。
- 作者确认编译及全部十项发现原型验收通过。
