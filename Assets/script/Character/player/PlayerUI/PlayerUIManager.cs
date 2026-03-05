using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace  SG
{
    public class PlayerUIManager : MonoBehaviour
    {
        [Header("NETWORK JOIN")] //测试网络连接
        [SerializeField]
        private bool StatrGameASClient;//是否以客户端形式加入游戏

        public static PlayerUIManager Instance; //单列模式

        private void Awake()
        {
            if (Instance == null)
            {
                Instance=this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            DontDestroyOnLoad(gameObject); //切换场景不销毁当前对象
        }


        private void Update()
        {
            if (StatrGameASClient)
            {
                StatrGameASClient = false;
                //关闭主机网络以客户端身份连接主机
                NetworkManager.Singleton.Shutdown();//关闭网络连接  
                //关闭网络以客户端启动
                NetworkManager.Singleton.StartClient();//启动客户连接
            }
        }
    }

}
