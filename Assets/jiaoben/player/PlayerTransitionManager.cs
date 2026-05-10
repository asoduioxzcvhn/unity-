using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 玩家跨场景保留管理器
/// 
/// 【核心原理】
/// 1. 单例模式（Singleton Pattern）：确保整个游戏中只有一个玩家实例存在
/// 2. DontDestroyOnLoad：告诉 Unity 在加载新场景时不要销毁这个物体
/// 
/// 【使用方法】
/// 将此脚本挂载到玩家（Player）游戏物体上即可。
/// 当切换场景时，玩家物体会自动保留，不会被销毁。
/// </summary>
public class PlayerTransitionManager : MonoBehaviour
{
    // ========== 单例模式 ==========
    // 静态变量：属于类本身而不是某个实例，全局只有一份
    // 任何脚本都可以通过 PlayerTransitionManager.Instance 访问到玩家
    public static PlayerTransitionManager Instance { get; private set; }

    // ========== 可配置参数 ==========
    [Header("场景切换设置")]
    [Tooltip("切换场景后玩家的出生点名称（在新场景中放一个空物体作为出生点）")]
    public string spawnPointTag = "SpawnPoint";

    /// <summary>
    /// Awake 在 Start 之前执行，适合做初始化工作
    /// 这里用来实现单例模式 + 跨场景保留
    /// </summary>
    private void Awake()
    {
        // ---------- 单例模式核心逻辑 ----------
        // 第一次创建时：Instance 为空，把自己赋值给 Instance
        // 第二次创建时（比如回到之前的场景）：Instance 已经有值了，说明已经有一个玩家了
        //                                      所以销毁重复的那个（也就是新场景里的）

        if (Instance == null)
        {
            // 第一次：我就是唯一的玩家实例
            Instance = this;

            // ★ 核心方法 ★
            // DontDestroyOnLoad：告诉 Unity "加载新场景时不要销毁我"
            // 正常情况下，切换场景时当前场景的所有物体都会被销毁
            // 调用这个方法后，这个物体会被移到一个特殊的 "DontDestroyOnLoad" 场景中
            DontDestroyOnLoad(gameObject);

            // 注册场景加载完成的回调事件
            // 每次新场景加载完成后，会自动调用 OnSceneLoaded 方法
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            // 已经存在一个玩家了，销毁这个重复的
            // 比如：场景A有玩家 → 跳转到场景B → 场景B里也放了一个玩家预制体
            // 这时候就会有两个玩家，需要销毁多余的那个
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 当新场景加载完成时自动调用
    /// 用于将玩家移动到新场景的出生点位置
    /// </summary>
    /// <param name="scene">加载的场景信息</param>
    /// <param name="mode">加载模式</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 在新场景中寻找带有指定标签的出生点
        GameObject spawnPoint = GameObject.FindGameObjectWithTag(spawnPointTag);

        if (spawnPoint != null)
        {
            // 找到出生点了，把玩家传送过去
            transform.position = spawnPoint.transform.position;
            Debug.Log($"玩家已传送到场景 [{scene.name}] 的出生点");
        }
        else
        {
            // 没找到出生点，给一个警告提示
            Debug.LogWarning($"场景 [{scene.name}] 中没有找到标签为 '{spawnPointTag}' 的出生点！");
        }
    }

    /// <summary>
    /// 当物体被销毁时，取消事件订阅，防止内存泄漏
    /// 这是一个好习惯：订阅了事件就要记得取消订阅
    /// </summary>
    private void OnDestroy()
    {
        // 只有当销毁的是真正的单例实例时才取消订阅
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}

// ========== 使用说明 ==========
//
// 【步骤1】将此脚本挂载到玩家 Player 物体上
//
// 【步骤2】在每个场景中创建一个空物体作为出生点：
//          - 创建空物体（Create Empty），命名为 "SpawnPoint"
//          - 在 Inspector 中设置它的 Tag 为 "SpawnPoint"
//          - 注意：你需要先在 Tag Manager 中添加 "SpawnPoint" 标签
//            （Edit → Project Settings → Tags and Layers → Tags → 点击 + 添加）
//          - 把这个空物体放到你希望玩家出现的位置
//
// 【步骤3】切换场景时使用：
//          SceneManager.LoadScene("场景名称");
//          玩家物体会自动保留并传送到新场景的出生点
//
// ========== 知识点总结 ==========
//
// 1. 单例模式：保证全局只有一个实例，通过 Instance 静态属性访问
// 2. DontDestroyOnLoad()：让物体在场景切换时不被销毁
// 3. SceneManager.sceneLoaded：场景加载完成的事件，可以注册回调函数
// 4. OnDestroy()：物体销毁时取消事件订阅，防止内存泄漏
