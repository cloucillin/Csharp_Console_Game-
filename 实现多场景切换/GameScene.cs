using System;
using System.Collections.Generic;
using System.Text;
using C_核心项目__贪吃蛇.Game对象和场景更新窗口;
using C_核心项目__贪吃蛇.游戏场景逻辑实现;

namespace C_核心项目__贪吃蛇.实现多场景切换
{
    internal class GameScene : ISceneUpdate
    {

        Map map;
        Snake snake;
        Food food;

        int updateIndex;
        public GameScene()
        {
            map = new Map();
            snake = new Snake(40,10);
            food = new Food(snake);
        }

        public void Update()
        {

            //降速
            if(updateIndex %9888 == 0)
            {
                map.Draw();
                food.Draw();

                snake.Move();

                snake.Draw();
                //移动完后检测是否碰撞

                //检测是否撞墙
                if (snake.CheckEnd(map))
                {
                    //结束逻辑
                    Game.ChangeScene(E_SceneType.End);
                }

                snake.CheckEatFood(food);

                updateIndex = 0;
            }
            updateIndex++;

            //重点补充 在控制台中 检测玩家输入 让程序不被检测卡住
            //判断有没有键盘输入 如果有才为true
            if (Console.KeyAvailable)//这会使循环变慢，调快降速间隔帧
            {

                //检测输入输出不能在间隔帧里面去处理 应该每次都检测 这样才准确

                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        snake.ChangeDir(E_MoveDir.Up);
                        break;
                    case ConsoleKey.A:
                        snake.ChangeDir(E_MoveDir.Left);
                        break;
                    case ConsoleKey.S:
                        snake.ChangeDir(E_MoveDir.Down);
                        break;
                    case ConsoleKey.D:
                        snake.ChangeDir(E_MoveDir.Right);
                        break;

                }

            }

        }
    }
}
