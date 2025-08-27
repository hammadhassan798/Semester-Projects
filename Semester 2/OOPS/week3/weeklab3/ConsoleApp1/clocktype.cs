using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ClockType
    {
        public int hour = 0;
        public int minute = 0;
        public int second = 0;
        public int elapseTime;
        public int remaintime;
        public int timedifference;

        public ClockType(int h, int min, int sec)
        {
            hour = h;
            minute = min;
            second = sec;
        }
        public int elapTime()
        {
            int time = 0;
            time= hour*3600+minute*60+second;
            elapseTime = time;
            return time;
        }
        public int remainingtiming()
        {
            int time = 0;
            time = 86400 - elapseTime;
            remaintime= time;
            return time;
        }
        public int timeDifference(int h1,int m1,int s1)
        {
            int timediff = 0;
            int time= h1*3600+m1*60+second;
            timediff =Math.Abs(elapseTime - (time));
            timedifference = timediff;
            return timedifference;
        }
        public void showTime()
        {
            Console.WriteLine("Elapse time : {0} secs", elapseTime);
            Console.WriteLine("Currenttime : {0} secs", timedifference);
        }
    }
    

}
