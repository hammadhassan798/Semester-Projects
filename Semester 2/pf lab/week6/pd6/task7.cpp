#include<iostream>
using namespace std;
string arrival(int hour,int minute,int exhour,int exmin);           //prototype
main()
{
    int hour,minute,exhour,exmin;
    string result;
    cout<<"Enter exam startung time (hour) : ";
    cin>>exhour;
    cout<<"Enter exam starting time (minute): ";
    cin>>exmin;
     cout<<"Enter student hour of arrival : ";
    cin>>hour;
    cout<<"Enter student minute of arrival : ";
    cin>>minute;
    result=arrival(hour,minute,exhour,exmin);
    cout<<result;
}
string arrival(int hour,int minute,int exhour,int exmin)
{
    string result;
    int remainhour,remainmin;
    int finalexamMinute=exhour*60+exmin;
    int finalArrivalminute=hour*60+minute;
    int diff=finalexamMinute-finalArrivalminute;
    int difference=abs(finalexamMinute-finalArrivalminute);     //abs for taking only magnitude
    int hourdiff=difference/60;
    int mindiff=difference%60;
    if(diff==0)
    {
        return "On time ";
    }
    if(diff<0)
    {
        if(difference<=30)
        {
            return "On time .\n "+ to_string(mindiff)+"minutes before exam";
        }
        else
        {
            return "Early \n "+to_string(hourdiff)+":"+to_string(mindiff)+" hours before the start .";
        }
        
    }
    else
        {
            return "Late \n"+to_string(hourdiff)+"hours"+to_string(mindiff);
        }
 }