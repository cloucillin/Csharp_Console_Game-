using System;
using System.Collections.Generic;
using System.Text;

namespace C_核心项目__贪吃蛇.游戏场景逻辑实现
{
    internal struct Position
    {
        public int x;
        public int y;

        //结构体里面不能有无参构造并且有参构造必须给所有成员变量初始化
        public Position(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        //贪吃蛇中 肯定是存在  位置的比较
        //各个游戏对象 都会去比较位置是不是重合
        //运算符重载来提供比较Position结构体的重载
        public static bool operator == (Position p1,Position p2)
        {
            if(p1.x == p2.x && p1.y == p2.y)
            {
                return true;
            }
            return false;
        }
        //还要注意条件运算符的配对实现
        public static bool operator !=(Position p1, Position p2)
        {
            if (p1.x == p2.x && p1.y == p2.y)
            {
                return false;
            }
            return true;
        }
    }
}
