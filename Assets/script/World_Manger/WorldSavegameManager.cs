using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SG
{
    public class WorldSavegameManager : MonoBehaviour //世界存储管理器
    {
        public static WorldSavegameManager instance; //单列模式

        [SerializeField] private int worldScenceIndex = 1;//序列化世界场景索引
        
        private void Awake()
        {
            //判断是否存在 场景中只能有一个世界存档管理器
            if (instance == null) 
            {
                instance=this;
            }
            else
            {
                Destroy(instance);
            }
        }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);//如果场景存在直达加载场景则管理器则销毁
        }

        public IEnumerator LoadNewGame() //协程加载场景游戏 异步加载场景
        {
            AsyncOperation loadopera = SceneManager.LoadSceneAsync(worldScenceIndex);//加载操作 根据scene场景索引加载场景
            yield return  null;
        }

        public int GetWolrdSceneIndex()
        {
            return worldScenceIndex;
        }
    } 
}

