using System;
using System.Diagnostics;
namespace DSA_B2
{

    public class Timing
    {
        private TimeSpan startingTime;
        private TimeSpan duration;

        public Timing()
        {
            startingTime = new TimeSpan(0);
            duration = new TimeSpan(0);
        }

        public void StartTime()
        {
            // Dọn rác để tránh sai lệch do GC
            GC.Collect();
            GC.WaitForPendingFinalizers();

            // Ghi nhận thời điểm bắt đầu đo
            startingTime = Process.GetCurrentProcess().Threads[0].UserProcessorTime;
        }

        public void StopTime()
        {
            // Ghi nhận thời gian CPU đã dùng kể từ lúc bắt đầu
            duration = Process.GetCurrentProcess().Threads[0].UserProcessorTime.Subtract(startingTime);
        }

        public TimeSpan Result()
        {
            // Trả về khoảng thời gian đã đo
            return duration;
        }
    }
}

