using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SG
{
    public class PlayerInputManager : MonoBehaviour
    {
        
        public static PlayerInputManager instance;
        
        public PlayerManager player; // 角色动画管理器
        
        Playercontoer playercontoer; //玩家控制器
        [Header("键盘输入")]
        //键盘输入
       [SerializeField] public Vector2 movementInput; //存储控制器上下左右的变化值用于玩家移动
 
        public float verticalInput; //垂直输入
        public float HorizonInput; //水平输入
        public float moveamount;//计算上下左右移动合
        
        [Header("鼠标输入")]
        //摄像机
        [SerializeField] public Vector2 CameraInput;
        public float CameraverticalInput; //垂直输入
        public float CameraHorizonInput; //水平输入


        [Header("Player Action input")] [SerializeField]
        private bool dodgeinput=false;

        private void Start()
        {
            SceneManager.activeSceneChanged += onscnenChange; //场景管理器添加事件 当场景更改时此函数执行
            DontDestroyOnLoad(gameObject);
            instance.enabled = false;
            
        }

        private void Awake() //单列化
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
          
        }

        private void onscnenChange(Scene oladscene, Scene newscene) //如果加载的场景是世界场景 激活玩家控制器
        {
            if (newscene.buildIndex == WorldSavegameManager.instance.GetWolrdSceneIndex())//判断当前加载的场景是否是世界场景
            {
                instance.enabled = true;//激活玩家控制器
            }
            else
            {
                instance.enabled = false;//不是则失活玩家控制器
            }
        }

        private void OnDestroy()
        {   //如果我们摧毁这个对象则取消该订阅事件
            SceneManager.activeSceneChanged -= onscnenChange;
        }

        //玩家创建时自动创建该玩家的控制器
        private void OnEnable()
        {
            if (playercontoer == null)
            {
                playercontoer=new Playercontoer();
                //将玩家控制器的移动变化值以Lambert表达式的形式以i为参数传入给movementInput，用于反应操作的变化值
                playercontoer.playermovent.movent.performed += i => movementInput = i.ReadValue<Vector2>();
                
                //将玩家鼠标输入的变化传入到以Lambert表达式的形式以i为参数传入给movementInput
                playercontoer.PlayerCamera.movement.performed += i => CameraInput = i.ReadValue<Vector2>();
                
                playercontoer.PlayerAction.dodge.performed+=i=>dodgeinput=true; //当按下时将触发闪避 dodgeinput为正数
            }
            playercontoer.Enable();//玩家操作启动
        }

        private void OnApplicationFocus(bool hasFocus) //应用焦点
        { //如果输入管理器启用 如果一个项目处于焦点 则另外项目无法控制
            if (enabled)
            {
                if (hasFocus) //获取焦点 启动 
                {
                    playercontoer.Enable(); //启动玩家控制器
                }
                else
                {
                    playercontoer.Disable();
                }
            }
        }

        public void Update()
        {//确保每帧更新移动

            handAllInputs();

        }

        private void handlePlayerMovementInput()
        {
            verticalInput = movementInput.y;//将输入存储器的y轴赋值给垂直输入
            HorizonInput = movementInput.x;//将输入存储器的x轴赋值给水平输入
            //将垂直输入的变化加水平输入的变化 和限制到0到1区间
            moveamount = Mathf.Clamp01(MathF.Abs(verticalInput)+Mathf.Abs(HorizonInput));

            if (moveamount <= 0.5 && moveamount > 0)  //如果输入变化在0到0.5区间则认为在行走 限定到0.5
            {
                moveamount = 0.5f;
            }
            else if (moveamount > 0.5 && moveamount <= 1)//如果输入变化在0.5到1区间则认为在行走 限定到1
            {
                moveamount = 1;
            }

            if (player == null)
            {
                return;
            }
            //为什么水平方向为0 因为我们没有锁定目标 没有锁定目标 角色保持行走和奔跑的状态 旋转面向移动方向 当锁定时角色会旋转面向锁定方向
            player.playerAniationManager.UpdateAnimationMovementParameters(0,moveamount);
        }

        private void HandleCameraMovementInput()
        { //将鼠标的输入变化传递给摄像机水平和垂直的两个变量
            CameraHorizonInput = CameraInput.x;
            CameraverticalInput = CameraInput.y;
        }

        private void handAllInputs() //所有输入
        {
            //键盘输入
            handlePlayerMovementInput(); 
            //鼠标输入
            HandleCameraMovementInput();

            handDodgeInput();
        }

        private void handDodgeInput() //输入闪避动作
        {
            if (dodgeinput)
            {
                dodgeinput = false;
                //执行闪避 //打开界面和菜单时不能执行闪避动作
                
                player.playerlocalmovent.attempttoperfromDodge();
            }
        }
    }
}

