using System;
using System.Collections.Generic;
using System.Text;
using C_核心项目__贪吃蛇.Game对象和场景更新窗口;

namespace C_核心项目__贪吃蛇.游戏场景逻辑实现
{
    internal class Food : GameObject
    {

        public Food(Snake snake)
        {
            RandomPos(snake);
        }

        public override void Draw()
        {

            Console.SetCursorPosition(pos.x, pos.y);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("¤");
        }
        //随机位置的行为  行为  和蛇的位置 有关系  有了蛇再考虑

        public void RandomPos(Snake snake)
        {
            Random r =new Random();
            int x = r.Next(2,Game.w / 2 -1) *2 ;
            int y = r.Next(1, Game.h - 4);
            this.pos =new Position(x, y);
            //先不赋值给this.pos还要判断
            //这个随机位置不能和墙重合也不能和蛇身体重合
            //得到蛇的同时得到墙
            if (snake.CheckSamePos(pos))//如果重合就会进if语句
            {
                //递归：如果重合则再随机一次直到不重合
                RandomPos(snake);
            }

        }

    }
}
