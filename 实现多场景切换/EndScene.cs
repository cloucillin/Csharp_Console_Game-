using System;
using System.Collections.Generic;
using System.Text;
using C_核心项目__贪吃蛇.Game对象和场景更新窗口;

namespace C_核心项目__贪吃蛇.实现多场景切换
{
    internal class EndScene : BeginOrEndBeginScene
    {
        public EndScene()
        {
            strTitle = "游戏结束";
            strOne = "回到开始界面";
        }

        public override void EnterJDoSomething()
        {
            //按J做什么逻辑
            if(nowSelIndex == 0)
            {
                Game.ChangeScene(E_SceneType.Begin);
            }
            else
            {
                Environment.Exit(0);
            }
        }
    }
}
