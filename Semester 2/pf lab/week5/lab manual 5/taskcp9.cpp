#include<iostream>
#include<iomanip>           //library for date format
using  namespace std;
string timetravel(int hour,int min );            //prototype
int main()
{
    int hours,min;
    string result;
    cout<<"Enter hours : ";
    cin>>hours;
    cout<<"Enter Minutes: ";
    cin>>min;
    result=timetravel(hours,min);       //calling a funtion
    cout<<result;
    return 0;
}
string timetravel(int hour,int min )
{
    min+=15;
    if(min>59)
    {
        min-=60;
        hour+=1;
        return to_string(hour)+":"+to_string(min);
    }
    if(min<0)
    {
        min+=60;
        hour-=1;
        return to_string(hour)+":"+to_string(min);
    }
    if(hour>23)
    {
       return to_string(hour-=24);
    }
    // setw sets the digit limited to 2 and setfill 0 means if 0 hour or minut it will be 00
    // stringstream ss;
    // ss<<setw(2)<<setfill('0')<<hour<<":"
    // <<setw(2)<<setfill('0')<<min;
    //     return ss.str();
    // string hourstr=(hour<10)? "0" +to_string(hour):to_string(hour);
    //     string minstr=(min<10)? "0" +to_string(min):to_string(min);
    // return hourstr + ":" +minstr;
}
