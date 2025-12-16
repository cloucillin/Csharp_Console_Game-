using System;
using System.Collections.Generic;
using System.Text;

namespace C_核心项目__贪吃蛇.游戏场景逻辑实现
{
    /// <summary>
    /// 蛇的移动方向
    /// </summary>
    enum E_MoveDir
    {
        /// <summary>
        /// 上
        /// </summary>
        Up,
        /// <summary>
        /// 下
        /// </summary>
        Down,
        /// <summary>
        /// 左
        /// </summary>
        Left,
        /// <summary>
        /// 右
        /// </summary>
        Right,
    }

    internal class Snake : IDraw
    {
        SnakeBody[] bodies;

        //申明一个成员变量来记录当前蛇的长度
        //不能用数组.Length这是得到数组空间长度
        //我们要的是非空长度
        int nowNum;

        //当前移动的方向
        E_MoveDir dir;

        public Snake(int x, int y)
        {
            //蛇身数组长度是要变化的
            //粗暴 申明200个 空间  游戏中 基本不会出现蛇长度达到200个身体
            bodies = new SnakeBody[200];

            bodies[0] =new SnakeBody(E_SnakeBody_Type.Head, x, y);
            nowNum = 1;

            dir = E_MoveDir.Right;

        } 

        public void Move()
        {

            //移动前
            //擦除最后一个位置
            SnakeBody lastBody = bodies[nowNum - 1];
            Console.SetCursorPosition(lastBody.pos.x, lastBody.pos.y);
            Console.Write("  ");

            //再蛇头移动之前 从蛇尾开始 不停的 让后一个位置 等于前一个的位置
            for(int i =nowNum - 1; i > 0; i--)
            {
                bodies[i].pos = bodies[i - 1].pos;

            }


            //再动
            switch (dir)
            {
                case E_MoveDir.Left:
                    bodies[0].pos.x-=2;
                    break;
                case E_MoveDir.Right:
                    bodies[0].pos.x+=2;
                    break;
                case E_MoveDir.Down:
                    ++bodies[0].pos.y;
                    break;
                case E_MoveDir.Up:
                    --bodies[0].pos.y;
                    break;
            }
        }

        //改变方向
        public void ChangeDir(E_MoveDir dir)
        {
            //只有头部的时候 可以直接左转右 右转左 上转下 下转上

            //有身体时 这种情况就不能直接转
            if(dir == this.dir ||
                nowNum >1 && //逻辑与的优先级大于逻辑或,整个式子会先算括号内部分
                (this.dir == E_MoveDir.Left && dir == E_MoveDir.Right ||
                this.dir == E_MoveDir.Right && dir == E_MoveDir.Left ||
                this.dir == E_MoveDir.Up && dir ==E_MoveDir.Down||
                this.dir == E_MoveDir.Down && dir == E_MoveDir.Up))
            {
                return;
            }
            //只要没有return 就记录外面传入的方向 之后就会按照这个方向去移动
            this.dir = dir;
        }


        public void Draw()
        {
            //画一节一节的身子
            for(int i = 0; i < nowNum; i++)
            {
                bodies[i].Draw();
            }
        }


        //撞墙撞身体结束逻辑

        //撞墙
        public bool CheckEnd(Map map)
        {
            //是否和墙体位置重合
            //蛇头位置和所有墙位置一一比对
            for(int i=0; i < map.walls.Length;i++)
            {
                if(bodies[0].pos == map.walls[i].pos)
                {
                    return true;
                }
            }
            //撞身体
            //蛇头位置和所有身体位置一一比对
            for(int i = 1; i < nowNum; i++)
            {
                if (bodies[0].pos == bodies[i].pos)
                {
                    return true;
                }
            }

            return false;
        }

       //吃食物相关:由于蛇身是私有的所以外部传入位置来判断是否和蛇身重合
       public bool CheckSamePos(Position p)
        {
            for(int i = 0; i < nowNum; i++)
            {
                if (bodies[i].pos == p)
                {
                    return true;
                }
            }
            return false;
        }

        //吃食物的逻辑
        public void CheckEatFood(Food food)
        {
            if(food.pos == bodies[0].pos)
            {
                //吃到了 就应该让食物 位置再随机 增加蛇身体的长度 。this代表自己
                food.RandomPos(this);

                //长身体
                Addbody();

            }
        }
       
        //长身体
        private void Addbody()
        {
            SnakeBody frontBody = bodies[nowNum - 1];
            //先长
            bodies[nowNum] = new SnakeBody(E_SnakeBody_Type.Body, frontBody.pos.x, frontBody.pos.y);

            //再加长度
            nowNum++;
        }
    }
}
