using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace SG
{
    public class PlayerlocalmoventManager : CharacterLocalmovtionManager //玩家移动管理器 继承角色移动
    {
    
        PlayerManager player;
        
       [HideInInspector] public float verticalMovement; //水平垂直移动用于动画混合树
       [HideInInspector] public float horizontalMovement;
       [HideInInspector] public float MoveAmount;
        
        private Vector3 movedirection;//移动方向
        private Vector3 targedRotationDirection;
        
        [Header("Movement settings")]
        [SerializeField] float walkingSpeed=2; //步行速度
        [SerializeField] float ruingSpeed=5;//奔跑速度
        [SerializeField] float RotationSpeed=15;//旋转速度

        [Header("Dodge")] 
        private Vector3 rollDirection;
        
        protected override void Awake()
        {
         
         player = GetComponent<PlayerManager>(); //获取自身的玩家管理器
            
        }

        protected override void Update()
        {
            base.Update();
            if (player.IsOwner)
            {
                player._characterNetworkManager.animationVireicalValueParamater.Value = verticalMovement;
                player._characterNetworkManager.animationHorizontalValueParamater.Value = horizontalMovement;
                player._characterNetworkManager.animationMoveamount.Value = MoveAmount;
            }
            else
            {
                MoveAmount = player._characterNetworkManager.animationMoveamount.Value;
                verticalMovement = player._characterNetworkManager.animationVireicalValueParamater.Value;
                horizontalMovement = player._characterNetworkManager.animationHorizontalValueParamater.Value;
                player.playerAniationManager.UpdateAnimationMovementParameters(0,MoveAmount);
            }
        }
        
        public void handleALLMovent() //处理玩家的所有移动
        {
            // if (player.isPerfromingAction)
            // {
            //     return;
            // }
            //
            //地面移动
            HandleGroundmovement();
            //旋转
            Handlerotation();
            
            //跳跃
            
            //跳跃移动
            
            //下落地面检测
            
         
        }

        private void getMovementValues() //获取水平和垂直输入
        {
            verticalMovement = PlayerInputManager.instance.verticalInput; //从输入里获取水平和垂直移动
            horizontalMovement = PlayerInputManager.instance.HorizonInput;
            MoveAmount = PlayerInputManager.instance.moveamount;

        }

        private void HandleGroundmovement() //控制地面行走和角色奔跑的移动方式
        {
            getMovementValues();
            //玩家移动基于摄像机方向和移动输入
            movedirection = PlayerCamer.instance.transform.forward*verticalMovement;//玩家的前进移动方向根据摄像机方向定义
            movedirection=movedirection+PlayerCamer.instance.transform.right*horizontalMovement; //玩家的水平左右移动根据摄像机方向的右向量变化进行定义
            movedirection.Normalize();//方向归一化
            movedirection.y = 0;//玩家不存在空中上下移动

            if (PlayerInputManager.instance.moveamount > 0.5f) //如果玩家移动输入变化大于0.5f
            {
                //奔跑速度
                player._characterController.Move(movedirection * ruingSpeed*Time.deltaTime);//玩家移动乘以跑步速度乘时间变化
            }
            else if(PlayerInputManager.instance.moveamount <=0.5f)
            {
                //步行速度
                player._characterController.Move(movedirection * walkingSpeed*Time.deltaTime);//玩家移动乘以步行速度乘时间变化
            }
            
            
        }

        private void Handlerotation() //旋转方向操作
        {
            targedRotationDirection = Vector3.zero;
            targedRotationDirection = PlayerCamer.instance.CameraObject.transform.forward*verticalMovement;
            targedRotationDirection=targedRotationDirection+PlayerCamer.instance.CameraObject.transform.right*horizontalMovement;
            targedRotationDirection.Normalize();
            targedRotationDirection.y = 0;

            if (targedRotationDirection == Vector3.zero)
            {
                targedRotationDirection = transform.forward; //没有获取任何旋转 则获取自身旋转
            }
            
            Quaternion newturnRoation=Quaternion.LookRotation(targedRotationDirection);
            Quaternion TargetRotation = Quaternion.Slerp(transform.rotation, newturnRoation, RotationSpeed*Time.deltaTime);
            transform.rotation=TargetRotation;
        }

        public void attempttoperfromDodge() //闪避方向
        {
            // if (player.isPerfromingAction) //如果玩家正在执行动作退出
            // {
            //     return;
            // }
            //
            if (PlayerInputManager.instance.moveamount > 0)
            {
                print(12331213);
                rollDirection=PlayerCamer.instance.CameraObject.transform.forward*PlayerInputManager.instance.verticalInput;
                rollDirection += PlayerCamer.instance.CameraObject.transform.right *
                                 PlayerInputManager.instance.HorizonInput;

                rollDirection.y = 0;
                rollDirection.Normalize();
                Quaternion PlayerRotation = Quaternion.LookRotation(rollDirection);
                player.transform.rotation = PlayerRotation;
                //执行闪避动画
                player.playerAniationManager.PlayerTargetActionAnimation("Roll_Forward_01",true,true);
            }
            else //如果我们不动执行后撤步
            {
                //执行后撤动画
            }
        }
        
        
    }

}
