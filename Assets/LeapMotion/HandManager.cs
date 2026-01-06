using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class HandManager : MonoBehaviour
{
    //プロバイダーを設定している前提で使用できる
    [SerializeField] private LeapServiceProvider provider;

    //目的の指が伸びているか
    public bool IsIndexExtended { get; private set; } //人差し指
    public bool IsMiddleExtended { get; private set; }//中指
    public bool IsPinkyExtended { get; private set; } //小指
    public bool IsRingExtended { get; private set; }  //中指
    public bool IsThumbExtended { get; private set; } //親指

    //指がどうなっているか
    public bool IsFullOpen { get; private set; }//全て開いているか
    public bool IsFullClose { get; private set; }//すべて閉じているか

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        IsFullClose = false;
        IsFullOpen = false;
        FingerState();
        FingerClose();
        FingerOpen();
    }

    void FingerState()
    {
        IsIndexExtended = false;
        IsMiddleExtended = false;
        IsPinkyExtended = false;
        IsRingExtended = false;
        IsThumbExtended = false;

        Frame frame = provider.CurrentFrame;
        foreach (Leap.Hand hand in frame.Hands)
        {
            if (!hand.IsLeft)
                continue;
            foreach (Finger finger in hand.fingers)
            {
                //指が伸びているとき
                if (finger.IsExtended)
                {
                    switch (finger.Type)
                    {
                        //人差し指
                        case Finger.FingerType.INDEX:
                            IsIndexExtended = true;
                            break;
                        //中指
                        case Finger.FingerType.MIDDLE:
                            IsMiddleExtended = true;
                            break;
                        //小指
                        case Finger.FingerType.PINKY:
                            IsPinkyExtended = true;
                            break;
                        //薬指
                        case Finger.FingerType.RING:
                            IsRingExtended = true;
                            break;
                        //親指
                        case Finger.FingerType.THUMB:
                            IsThumbExtended = true;
                            break;
                    }
                }
            }
        }
    }
    void FingerClose()
    {
        if (!IsIndexExtended &&
            !IsMiddleExtended &&
            !IsPinkyExtended &&
            !IsRingExtended &&
            !IsThumbExtended)
        {
            IsFullClose = true;
        }
    }
    void FingerOpen()
    {
        if (IsIndexExtended &&
            IsMiddleExtended &&
            IsPinkyExtended &&
            IsRingExtended &&
            IsThumbExtended)
        {
            IsFullOpen = true;
        }
    }
}