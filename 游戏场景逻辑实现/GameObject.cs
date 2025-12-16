using System;
using System.Collections.Generic;
using System.Text;

namespace C_核心项目__贪吃蛇.游戏场景逻辑实现
{

    //在实现过程中我们不会new游戏对象类，而是new地图，食物，蛇类，游戏对象是他们的抽象申明成抽象类
    internal abstract class GameObject : IDraw
    {
        //应该在这里设置一个x y 的位置信息的我们可以把他们作为数据集合写在一个结构体中
        //游戏对象位置
        public Position pos;

        //继承接口的方法可以是抽象方法 
        //可以继承接口后 把接口中的行为 变成 抽象行为
        //供子类实现  因为是抽象行为 所以子类中是必须去实现
        public abstract void Draw();

    }
}
//具体的实现交给子类