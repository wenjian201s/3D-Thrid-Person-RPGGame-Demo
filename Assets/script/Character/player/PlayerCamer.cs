using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SG
{
    public class PlayerCamer : MonoBehaviour //玩家摄像机
    {
        public static PlayerCamer instance;

        public Camera CameraObject;
        public PlayerManager player;
        
        private Vector3 CameraObjectPosition;//当摄像机域物体发送碰撞改变这个位置变量
        [SerializeField] public Transform CameraPivotTranform;
        
        [SerializeField]private float UpAndDownRotationSpeed = 220;//上下角度速度
        [SerializeField]private float LeftAndRightRotationSpeed = 220;//上下角度速度
        [SerializeField] private float MinimunPivot = -30;//最小旋转轴心 向下看的最低点
        [SerializeField] private float MaximunPivot = 60;//最大旋转轴心 //向上看的最高点
        [SerializeField] private float CameraCollisionRadius=0.2f; //摄像机碰撞偏移
        [SerializeField] LayerMask collisionLayer;//序列号图层遮罩
        //调整摄像机
        [Header("Camera Settings")]
        private float CameraSmoothSpeed=1;//摄像机平滑速度 表示摄像机移动到角色所需要的时间
        [Header("Camera Values")]
        private Vector3 CameraVelocity;//摄像机速度

        [SerializeField] private float leftAndRightLookAngle; //左右视角角度
        [SerializeField] private float UpAndDownLookAngle;//上下视角角度

        private float cameraZpostion; //默认摄像机z位置 //因为碰撞到物体是拉近摄像机
        private float targetCameraZPostion; //摄像机目标位置

        private void Awake()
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

        private void Start()
        {
            DontDestroyOnLoad(gameObject); //切换场景不销毁该对象 
            cameraZpostion = CameraObject.transform.localPosition.z; 
        }

        public void handleALLCamerActions() //处理所有摄像机动作
        {
            print(player.name);
            if (player != null)
            {
                //跟随玩家
                handleFollowtarget();

                //目标旋转
                HandleRotation();

                //环境碰撞
                handleCollisions();
            }
            
       
       
        }

        private void handleFollowtarget() //跟随目标
        {
            Vector3 targetCamersPostion = Vector3.SmoothDamp(transform.position, player.transform.position,
                ref CameraVelocity, CameraSmoothSpeed * Time.deltaTime);
          
            transform.position = targetCamersPostion;
            
        }

        private void HandleRotation()
        {
            //如果被锁定将强制朝向目标 否则旋转正常
            
            //普通旋转 //摄像机输入的水平左右旋转
            leftAndRightLookAngle += (PlayerInputManager.instance.CameraHorizonInput * LeftAndRightRotationSpeed) *
                                     Time.deltaTime;
            //摄像机输入的垂直上下旋转
            UpAndDownLookAngle-= (PlayerInputManager.instance.CameraverticalInput * UpAndDownRotationSpeed) *
                                 Time.deltaTime;
            //钳制上下角度
            UpAndDownLookAngle = Mathf.Clamp(UpAndDownLookAngle, MinimunPivot, MaximunPivot);
            
            Vector3 CameraRotation =Vector3.zero;
            Quaternion targetRotation;
            //左右旋转
           
            CameraRotation.y = leftAndRightLookAngle;
            targetRotation=Quaternion.Euler(CameraRotation);
            transform.rotation=targetRotation;
            
            
            //上下旋转
            CameraRotation =Vector3.zero;
            CameraRotation.x = UpAndDownLookAngle;
            targetRotation = Quaternion.Euler(CameraRotation);
           CameraPivotTranform.localRotation=targetRotation;

        }

        private void handleCollisions()
        {
            targetCameraZPostion = cameraZpostion;
            RaycastHit hit;//射线检测碰撞变量
            //投射方向
             Vector3 direction=CameraObject.transform.position-CameraPivotTranform.position;
             direction.Normalize();
             //检测摄像机前方是否有物体
             if (Physics.SphereCast(CameraPivotTranform.position, CameraCollisionRadius, direction, out hit,
                     Mathf.Abs(targetCameraZPostion),collisionLayer)) //摄像机位置的球体空间 摄像机方向上碰撞到物体执行
             {
                 float distanceFromHitObject=Vector3.Distance(CameraPivotTranform.position, hit.point);//计算接触到碰撞的距离
                 targetCameraZPostion =-( distanceFromHitObject-CameraCollisionRadius); //拉近摄像机距离
             }
                
             //如果目标位置小于碰撞半径 提交碰撞半径 摄像机后拉
             if (Mathf.Abs(targetCameraZPostion) < CameraCollisionRadius)
             {
                 targetCameraZPostion = -CameraCollisionRadius; 
             }
            
             //应用最终变化
             CameraObjectPosition.z=Mathf.Lerp(CameraObject.transform.localPosition.z,targetCameraZPostion,0.2f); //线性插值变化摄像机z值
             CameraObject.transform.localPosition=CameraObjectPosition;

        }
    }
}
