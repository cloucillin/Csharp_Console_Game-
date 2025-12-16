using System;
using System.Collections.Generic;
using System.Text;
using C_核心项目__贪吃蛇.Game对象和场景更新窗口;

namespace C_核心项目__贪吃蛇.实现多场景切换
{
    internal class BeginScene : BeginOrEndBeginScene
    {
        public BeginScene()
        {
            strTitle = "贪吃蛇";
            strOne = "开始游戏";
           
        }
        public override void EnterJDoSomething()
        {
            //按J键做什么的逻辑
            if(nowSelIndex == 0)
            {
                Game.ChangeScene(E_SceneType.Game);
            }
            else
            {
                Environment.Exit(0);
            }
        }
    }
}
