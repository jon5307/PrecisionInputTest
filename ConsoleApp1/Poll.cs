using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Input;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Concurrent;

namespace Test
{
    class Poll
    {
        public int pollingRate = 8000;
        public int targetKey = 0x20;

        public struct InputEvent
        {
            public int key;
            public double timestamp;
        }

        public ConcurrentQueue<InputEvent> inputQueue = new ConcurrentQueue<InputEvent>();

        private Thread inputThread;
        private bool isRunning = true;
        private Stopwatch globalTimer;

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        public void Start(Stopwatch mainTimer)
        {
            globalTimer = mainTimer;
            isRunning = true;

            inputThread = new Thread(InputLoop);
            inputThread.IsBackground = true;
            inputThread.Priority = System.Threading.ThreadPriority.Highest;
            inputThread.Start();

            Console.WriteLine($"입력 스레드 시작 ({pollingRate}Hz)");
        }

        public void OnDestory()
        {
            isRunning = false;
            if (inputThread != null && inputThread.IsAlive)
            {
                inputThread.Join(100);
            }
            Console.WriteLine("입력 스레드 종료");
        }

        public void InputLoop()
        {
            int sleepTime = 1000 / pollingRate;
            bool wasPressed = false;
            while (isRunning)
            {
                bool isPressed = (GetAsyncKeyState(targetKey) & 0x8000) != 0;
                if (isPressed && !wasPressed)
                {
                    InputEvent inputEvent = new InputEvent
                    {
                        key = targetKey,
                        timestamp = globalTimer.Elapsed.TotalSeconds
                    };
                    inputQueue.Enqueue(inputEvent);
                }
                wasPressed = isPressed;
                Thread.Sleep(sleepTime);
            }
        }


    }
}
