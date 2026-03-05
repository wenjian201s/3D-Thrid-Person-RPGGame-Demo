using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace  SG  //命名空间
{
    public class TitleScreenManager : MonoBehaviour //主菜单场景管理器
    {
        public void StartNetWorkAsHost() //启动网络连接
        {
            NetworkManager.Singleton.StartHost();// 网络管理器单独实例化以主机身份连接host
        }

        public void startNewGame() //开始新的游戏
        {
            StartCoroutine(WorldSavegameManager.instance.LoadNewGame()); //调用世界管理器实例化加载场景 
        }  
    }
}

