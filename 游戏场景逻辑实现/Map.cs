using System;
using System.Collections.Generic;
using System.Text;
using C_核心项目__贪吃蛇.Game对象和场景更新窗口;

namespace C_核心项目__贪吃蛇.游戏场景逻辑实现
{
    internal class Map : IDraw
    {
        public Wall[] walls;

        public Map()
        {
            walls = new Wall[Game.w + (Game.h - 3) * 2];
            int index = 0;
            for(int i =0; i < Game.w; i += 2)
            {
                walls[index] = new Wall(i, 0);
                ++index;
            }

            for(int i =0;i< Game.w; i+=2)
            {
                walls[index] = new Wall(i, Game.h - 2 );
                ++index;
            }

            for(int i =1;i<Game.h - 2; i++)
            {
                walls[index] = new Wall(0,i);
                ++index;
            }

            for (int i = 1; i < Game.h - 2; i++)
            {
                walls[index] = new Wall(Game.w -2 , i);
                ++index;
            }

        }

        public void Draw()
        {
            for(int i =0; i< walls.Length; i++)
            {
                //就是每一个墙壁自己画自己
                walls[i].Draw();
            }
        }
    }
}
