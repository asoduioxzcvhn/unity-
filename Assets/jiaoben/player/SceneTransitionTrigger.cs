using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 场景切换触发器
/// 
/// 【功能】
/// 当玩家进入触发区域时，自动加载指定的下一个场景
/// 
/// 【使用方法】
/// 1. 创建一个空物体（或者用已有的物体）
/// 2. 添加一个 BoxCollider2D（2D游戏）组件，勾选 "Is Trigger"（设为触发器）
/// 3. 调整 Collider 的大小和位置（比如放在关卡终点/门口的位置）
/// 4. 挂载此脚本，在 Inspector 中填写要跳转的场景名称
/// 5. 确保目标场景已添加到 Build Settings 中
///    （File → Build Settings → 把场景拖进 "Scenes In Build" 列表）
/// </summary>
public class SceneTransitionTrigger : MonoBehaviour
{
    [Header("场景切换设置")]
    [Tooltip("要加载的目标场景名称（必须和 Build Settings 中的场景名一致）")]
    public string targetSceneName = "changjing2";

    /// <summary>
    /// 当有物体进入触发器时自动调用（2D版本）
    /// </summary>
    /// <param name="collision">进入触发器的物体信息</param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 检查进入触发器的是不是玩家
        // 这里用 Tag 来判断，确保你的玩家物体的 Tag 设为 "Player"
        if (collision.CompareTag("player"))
        {
            Debug.Log($"玩家触发了场景切换 → 加载场景: {targetSceneName}");

            // 加载目标场景
            // 这会卸载当前场景，加载新场景
            // 但因为玩家有 DontDestroyOnLoad，所以玩家不会被销毁
            SceneManager.LoadScene(targetSceneName);
        }
    }
}

// ========== 使用步骤 ==========
//
// 【步骤1】确保场景已添加到 Build Settings：
//          File → Build Settings → 把 Scene1 和 Scene2 都拖进去
//
// 【步骤2】在场景1中创建触发区域：
//          - 创建空物体，命名为 "SceneTransition" 或 "Door" 之类的
//          - 添加 BoxCollider2D 组件
//          - ★ 勾选 "Is Trigger" ★（很重要！不勾选的话不会触发 OnTriggerEnter2D）
//          - 调整 Collider 大小，覆盖你想要的触发范围
//
// 【步骤3】挂载此脚本：
//          - 把 SceneTransitionTrigger 脚本拖到这个物体上
//          - 在 Inspector 中把 Target Scene Name 改成你的目标场景名
//            比如 "Scene2" 或者你实际的场景文件名（不需要 .unity 后缀）
//
// 【步骤4】确保玩家的 Tag 是 "Player"：
//          - 选中玩家物体 → Inspector 顶部 → Tag → 选择 "Player"
//          - "Player" 是 Unity 自带的标签，不需要额外添加
//
// 【步骤5】确保玩家身上有 Collider2D 和 Rigidbody2D：
//          - 触发器检测需要至少一方有 Rigidbody2D
//          - 玩家通常已经有了（因为需要物理移动）
