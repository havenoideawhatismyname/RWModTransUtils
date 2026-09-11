using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RWModTransUtils.Misc;

namespace RWModTransUtils.Core
{
    [Credits(author: "选择部分")]
    public class HookManager
    {
        public class HookData
        {
            public string ID;
            public bool isInitialized;

            public Action InitializeHooks;
            public Action UnInitializeHooks;
            public bool RequireSingleThread { get; set; } = false;
        }

        public static Dictionary<string, HookData> datas = new Dictionary<string, HookData>();

        public static void Initialize()
        {
            // 注册所有不需要单线程的钩子
            var parallelHooks = datas.Where(kv => !kv.Value.RequireSingleThread).ToList();
            if (parallelHooks.Count > 0)
            {
                var options = new ParallelOptions { MaxDegreeOfParallelism = 15 };
                Parallel.ForEach(parallelHooks, options, kv =>
                {
                    var data = kv.Value;
                    if (data.InitializeHooks != null && !data.isInitialized)
                    {
                        try
                        {
                            lock (data)
                            {
                                if (!data.isInitialized)
                                {
                                    data.InitializeHooks.Invoke();
                                    data.isInitialized = true;
                                    Plugin.Logger.LogDebug($"Initialized hooks for {kv.Key}");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Plugin.Logger.LogError($"Error initializing hooks for {kv.Key}: {ex.Message}");
                        }
                    }
                });
            }

            // 串行注册所有需要单线程的钩子（避免 Harmony 内部冲突）
            var singleThreadHooks = datas.Where(kv => kv.Value.RequireSingleThread).ToList();
            foreach (var kv in singleThreadHooks)
            {
                var data = kv.Value;
                if (data.InitializeHooks != null && !data.isInitialized)
                {
                    try
                    {
                        data.InitializeHooks.Invoke();
                        data.isInitialized = true;
                        Plugin.Logger.LogDebug($"Initialized hooks for {kv.Key} (single-threaded)");
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogError($"Error initializing hooks for {kv.Key}: {ex.Message}");
                    }
                }
            }
        }

        public static void Register(string ID, HookData data)
        {
            if (data == null)
                throw new Exception("Hook data can not be null");

            data.ID = ID;

            if (!datas.Keys.Contains(ID))
            {
                datas.Add(ID, data);
                return;
            }

            Plugin.Logger.LogError($"Hook already registered: {ID}");
        }
    }
}
