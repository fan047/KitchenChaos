<p align="center">
  <img src="Assets/_Assets/Textures/KitchenChaosLogo_cn.png" alt="厨房大乱斗" width="360">
</p>

# 厨房大乱斗 · Kitchen Chaos

一款用 Unity 和 C# 制作的单人厨房游戏。你有 **60 秒**，要在切菜、煎肉和装盘之间安排好时间，尽可能多地完成订单。厨房里最多同时挂着 4 张订单，先做哪一道由你决定。

本项目基于 Code Monkey 的 Kitchen Chaos 课程开发，加入了中文教程、按键提示、出餐反馈和开局倒计时动效。

## 运行项目

准备好 Unity Hub、**Unity 2022.3.62f3**、Git 和 Git LFS。模型、贴图、音频和字体由 Git LFS 管理。

```sh
git lfs install
git clone https://github.com/fan047/KitchenChaos.git
cd KitchenChaos
git lfs pull
```

1. 在 Unity Hub 中添加刚克隆的 `KitchenChaos` 目录，用上述版本打开，等待依赖和资源导入完成。
2. 打开 [MainMenuScene](Assets/Scenes/MainMenuScene.unity)，点击 Unity 编辑器的 **Play**，再点击「开始游戏」。
3. 在教程页按交互键（默认 `E`），3 秒倒计时结束后开始计时。

调试厨房时，可以直接打开 [GameScene](Assets/Scenes/GameScene.unity) 进入教程页。

## 默认操作

| 操作 | 键盘 | 手柄（Xbox 布局） |
| --- | --- | --- |
| 移动 | `W A S D` 或方向键 | 左摇杆 |
| 继续教程、拿取、放下、装盘、出餐 | `E` | `A` |
| 在切菜台切一刀 | `F` | `X` |
| 暂停或继续 | `Esc` | `Menu` / `Start` |

暂停后打开选项，可以调整音乐和音效音量、重新绑定按键。游戏会保存改键设置，教程页会显示当前绑定。

## 做出第一份订单

以芝士汉堡为例，先看订单栏里有没有 **Cheeseburger**。

1. 从食材柜取一块芝士，放到切菜台上，按 3 次 `F` 切片。
2. 把生肉饼放上炉灶。趁它煎制的 3 秒去取盘子，回来后手持盘子，面向炉灶按 `E` 装入熟肉饼。肉饼煎熟后再留在锅里 5 秒就会烧焦。
3. 用盘子收好芝士片，再把盘子放到空柜台上。取一份面包，面向盘子按 `E` 加入面包。
4. 拿起餐盘，到出餐台按 `E` 提交。只要盘里的食材与任意一张待完成订单完全匹配，就记一次成功，装盘顺序不限。

| 订单 | 需要装盘的食材 |
| --- | --- |
| 汉堡（Burger） | 面包、熟肉饼 |
| 芝士汉堡（Cheeseburger） | 面包、熟肉饼、芝士片 |
| 巨无霸汉堡（MEGAburger） | 面包、熟肉饼、芝士片、番茄片、卷心菜丝 |
| 沙拉（Salad） | 番茄片、卷心菜丝 |

## 开发入口

| 想调整的内容 | 对应文件 |
| --- | --- |
| 开局倒计时、回合时长、暂停和结算 | [KitchenGameManager.cs](Assets/Scripts/KitchenGameManager.cs) |
| 订单生成间隔、数量上限和出餐判定 | [DeliveryManager.cs](Assets/Scripts/DeliveryManager.cs) |
| 菜单和配方 | [食谱列表](Assets/ScriptableObjects/RecipeSO/_RecipeListSO.asset) 和 [食材与加工配置](Assets/ScriptableObjects) |
| 柜台交互和场景中的柜台外观 | [柜台脚本](Assets/Scripts/Counters) 和 [柜台预制体](Assets/Prefabs/Counters) |
| 默认按键和运行时改键 | [PlayerInputActions.inputactions](Assets/Settings/PlayerInputActions.inputactions) 和 [GameInput.cs](Assets/Scripts/GameInput.cs) |
| 教程、倒计时、炉灶预警和出餐提示 | [UI 脚本](Assets/Scripts/UI) |
