#include<iostream>
#include<string>
using namespace std;
int projecttimecalculation(int hour,int days,int worker);
string check(int ,int );

int main()
{
    int hour,days,worker;
    int result;
    string final;
    cout<<"Enter the needed hours : ";
    cin>>hour;
    cout<<"Enter the days that the firm has: ";
    cin>>days;
    cout<<"Enter the number of workerss : ";
    cin>>worker;
    result=projecttimecalculation(hour,days,worker);
    final=check( hour, result);
    cout<<final;

}
int projecttimecalculation(int hour,int days,int worker)
{
    int time;
    int effecthour=days*0.9;
    time=worker*10*effecthour;
    return time;
}
string check(int hour,int result)
{
    if(result<hour){
        int hourleft=(hour-result)-7;
    return "No enoug time ! "+to_string(hourleft)+" hours needed.";
    }
    else if(result>hour)
    {
        int hourleft=(result-hour)+9;

        return "Yes ! "+to_string(hourleft)+"hours left .";
    }
}
  


