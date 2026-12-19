# Dungreed Gold Boon

《Dungreed》的金币增益 Mod：每次成功花费金币时，余额不会减少，而是增加相同数额。

## 行为

- 原本会扣除 `N` 金币的购买，结算后变为增加 `N` 金币。
- 金币不足时仍会像原版一样购买失败。
- 商店重掷、食物、服务等所有调用 `Player.UseMoney` 的消费都会生效。
- 同步更新 `lastMoney` 与当前楼层获得金币统计，并避免整数溢出为负数。
- 零元或负数金额不改变原版处理路径。

## 安装

1. 为 32 位 Mono 版 Dungreed 安装
   [BepInEx 5.4.23.6 x86](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)。
2. 下载本仓库 GitHub Release 中的 `DungreedGoldBoon.zip`，或直接下载
   `dist/DungreedGoldBoon.dll`。
3. 将 `DungreedGoldBoon.dll` 放入：

   ```text
   Dungreed\BepInEx\plugins\DungreedGoldBoon.dll
   ```

4. 启动游戏。`BepInEx\LogOutput.log` 中出现
   `Gold Boon enabled` 即表示已加载。

卸载时退出游戏并删除该 DLL。

## 兼容性

- 游戏：Steam Windows 版 Dungreed，AppID `753420`
- 验证版本：游戏 build `12998126`
- 加载器：BepInEx `5.4.23.6`（x86）
- 插件版本：`1.0.0`

这是 BepInEx 代码插件。当前 Dungreed 官方 Steam 创意工坊是
“Custom Costume WorkShop”，客户端上传流程只接受 `metadata.json` 和 PNG 服装资源，
并固定使用 `Costume` 标签；它不会加载或执行插件 DLL。因此本 Mod 只能通过 GitHub
Release 分发，不能作为可执行 Steam 工坊物品上传。若游戏未来开放代码 Mod 工坊，
本仓库的 `dist` 目录仍可作为发布包输入。

## 从源码构建

需要 .NET SDK 8、已安装 BepInEx 的 Dungreed 目录：

```powershell
dotnet build .\DungreedGoldBoon.csproj -c Release `
  -p:DungreedDir="D:\steam\steamapps\common\Dungreed" `
  -p:BepInExCoreDir="D:\steam\steamapps\common\Dungreed\BepInEx\core"
```

生成的程序集位于 `bin\Release\netstandard2.0\DungreedGoldBoon.dll`。

