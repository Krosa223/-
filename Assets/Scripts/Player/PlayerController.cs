using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;//加入头文件 

public class PlayerControler : MonoBehaviour    	//unity自动创建的类
{

    public Player1_InputControler inputControler;     //创建一个control对象（后面几点模板程序，调用的对象名都参照的这里创建的这个）
    public Vector2 inputDirection;     //创建一个公开变量用来存储二维向量值，公开变量可以在unity编辑器可视化界面中查看和修改
    private Rigidbody2D rb;
    //public Rigidbody2D rb;
    private float speed = 5;

    private void Awake()     //Awake 在第1帧前执行一次，通常在其内为对象成员初始化
    {
        inputControler = new Player1_InputControler();
        rb = GetComponent<Rigidbody2D>();
    }

    //下面是InputSystem必备的两个函数组件，固定写法。
    private void OnEnable()     //在启动时（启动可以理解为控制人物被启用）inputcontrol也要启动
    {
        inputControler.Enable();
    }

    private void OnDisable()     //在关闭时（关闭可以理解为人物被关闭）inputcontrol也要关闭
    {
        inputControler.Disable();
    }

    private void Update()     // Update每一帧被调用一次，这里放置被持续检测的属性
    {
        inputDirection = inputControler.GamePlay.Move.ReadValue<Vector2>(); //获取玩家输入的移动方向 
    }

    private void FixedUpdate()  // FixedUpdate不论在何种设备上都表现为每秒被调用50次，这里放置物理相关的属性，可以保证物理属性在不同设备上的一致性
    {
        Move();
    }

    private void Move()
    {
        rb.velocity = new Vector2(inputDirection.x * speed , rb.velocity.y);
        if (inputDirection.x != 0)     //当输入方向不为0时
            transform.localScale = new Vector3(inputDirection.x > 0 ? 1 : -1, 1, 1); //根据输入方向改变角色的朝向    
    }
}	