using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SG
{
    public class PlayerManager : CharacterManager
    {
        
        [HideInInspector]public PlayerAniationManager playerAniationManager;
        [HideInInspector]public PlayerlocalmoventManager playerlocalmovent; //存储玩家移动管理器
        protected override void Awake()
        {
            base.Awake();
            //编写仅玩家移动的逻辑
            playerlocalmovent = GetComponent<PlayerlocalmoventManager>(); //获取自身脚本的玩家移动管理器
            playerAniationManager=GetComponent<PlayerAniationManager>();
        }

        override protected void Update()
        {
            
            base.Update();
            if (!IsOwner) //如果不是我的角色 则退出玩家管理
            {
                return;
            }
            playerlocalmovent.handleALLMovent();//玩家所有移动操作
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (IsOwner)//如果当前角色为玩家操控角色
            {
                PlayerCamer.instance.player = this; //将玩家赋值给摄像机 用于摄像机锁定玩家
                PlayerInputManager.instance.player = this;

            }
        }

        protected override void LateUpdate()
        { 
            if (!IsOwner) //如果不是摄像机所有者则退出
            {
                return;
            }
            base.LateUpdate();
            PlayerCamer.instance.handleALLCamerActions(); //延迟更新 里实现摄像机处理操作
            
        }
    }
}

