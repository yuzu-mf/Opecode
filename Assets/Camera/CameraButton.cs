using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraButton : MonoBehaviour
{
    //ボタンの色変更
    [SerializeField] private Renderer upButton;
    [SerializeField] private Renderer downButton;
    [SerializeField] private Renderer leftButton;
    [SerializeField] private Renderer rightButton;

    private Color normal = Color.green;
    private Color pressed = Color.red;

    private bool isUp = false;
    private bool isDown = false;
    private bool isLeft = false;
    private bool isRight = false;

    private void Start()
    {
        upButton.material.color = normal;
        downButton.material.color = normal;
        leftButton.material.color = normal;
        rightButton.material.color = normal;

        isUp = false;
        isDown = false;
        isLeft = false;
        isRight = false;
    }

    private void SetDirection(bool up, bool down, bool left, bool right)
    {
        isUp = up;
        isDown = down;
        isLeft = left;
        isRight = right;
    }

    //上
    public void OnHandContactStayUp_NoArg()
    {
        SetDirection(true, false, false, false);
        upButton.material.color = pressed;
    }
    public void OnHandContactExitUp_NoArg()
    {
        isUp = false;
        upButton.material.color = normal;
    }
    //下
    public void OnHandContactStayDown_NoArg()
    {
        SetDirection(false, true, false, false);
        downButton.material.color = pressed;
    }
    public void OnHandContactExitDown_NoArg()
    {
        isDown = false;
        downButton.material.color = normal;
    }
    //左
    public void OnHandContactStayLeft_NoArg()
    {
        SetDirection(false, false, true, false);
        leftButton.material.color = pressed;
    }
    public void OnHandContactExitLeft_NoArg()
    {
        isLeft = false;
        leftButton.material.color = normal;
    }
    //右
    public void OnHandContactStayRight_NoArg()
    {
        SetDirection(false, false, false, true);
        rightButton.material.color = pressed;
    }
    public void OnHandContactExitRight_NoArg()
    {
        isRight = false;
        rightButton.material.color = normal;
    }

    public bool OnUp()
    {
        return isUp;
    }
    public bool OnDown()
    {
        return isDown;
    }
    public bool OnLeft()
    {
        return isLeft;
    }
    public bool OnRight()
    {
        return isRight;
    }
    public void SetFinger(bool set)
    {
        isUp = set;
        isDown = set;
        isLeft = set;
        isRight = set;
    }
}