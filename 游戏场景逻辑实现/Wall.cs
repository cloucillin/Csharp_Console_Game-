using System;
using System.Collections.Generic;
using System.Text;

namespace C_核心项目__贪吃蛇.游戏场景逻辑实现
{
    internal class Wall : GameObject
    {

        public Wall(int x,int y)
        {
            pos = new Position(x, y);
        }

        public override void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("■");
        }
    }
}
