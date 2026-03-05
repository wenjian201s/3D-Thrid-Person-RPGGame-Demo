using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SG
{
    public class characteranimtionManager : MonoBehaviour
    {
        CharacterManager character;

        private float verical;
        private float horizontal;

        protected virtual void Awake()
        {
            character = GetComponent<CharacterManager>();
        }

        public void UpdateAnimationMovementParameters(float HorizontalValue, float VerticalValue)
        {
            character.animator.SetFloat("Horizontal",HorizontalValue,0.1f,Time.deltaTime);
            character.animator.SetFloat("Vertical",VerticalValue,0.1f,Time.deltaTime);
        }

        public virtual void PlayerTargetActionAnimation(string targetanimation,bool isperfromingAction,bool applyRootMotion=true) //玩家目标动画
        {
            character.animator.applyRootMotion=applyRootMotion;
            character.animator.CrossFade(targetanimation,0.2f);//角称淡入淡出
            //在执行动作时阻止玩家执行新的动作 ture阻止 false可以执行  受到伤害阻止执行
            character.isPerfromingAction = isperfromingAction;
        }
        
        
    }

}