using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using static Test.Poll;

namespace Test
{
    class Program
    {
        static Stopwatch globalTimer = new Stopwatch();
        static int framerate = 30;

        static void Main(string[] args)
        {
            globalTimer.Start();
            Poll pollInput = new Poll();


            Console.WriteLine("=== 고정밀 입력 테스트 시작 ===");
            Console.WriteLine($"타겟 키: 스페이스 (0x20)");
            Console.WriteLine($"프레임: {framerate}fps");
            Console.WriteLine("ESC를 누르면 종료합니다.\n");

            pollInput.Start(globalTimer);

            bool isGameRunning = true;
            double previousTime = globalTimer.Elapsed.TotalMilliseconds;

            while (isGameRunning)
            {
                double currentTime = globalTimer.Elapsed.TotalMilliseconds;
                double deltaTime = currentTime - previousTime;
                previousTime = currentTime;

                if ((Poll.GetAsyncKeyState(0x1B) & 0x8000) != 0)
                {
                    isGameRunning = false;
                }

                while (pollInput.inputQueue.TryDequeue(out InputEvent inputEvent))
                {
                    int inputKey = inputEvent.key;
                    double accurateTime = inputEvent.timestamp;
                    double frameTime = globalTimer.Elapsed.TotalSeconds;
                    double diff = frameTime - accurateTime;
                    Console.WriteLine($"키: {inputKey}\t 타임스탬프: {accurateTime:F5}s\t 프레임 종속: {frameTime:F5}s\t 차이: {diff*1000:F0}ms");
                }
                double targetTime = currentTime + (1000.0 / framerate);
                while (globalTimer.Elapsed.TotalMilliseconds < targetTime)
                {
                    Thread.SpinWait(1);
                }
            }

            // 4. 종료 처리
            pollInput.OnDestory();
            Console.WriteLine("프로그램이 종료되었습니다.");
        }
    }

}