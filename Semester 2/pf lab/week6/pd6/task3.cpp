#include<iostream>
using namespace std;
string sign(string month ,string date );
main(){
    string month,date,final;
    cout<<"Enter the day of the birth : ";
    cin>>date;
    cout<<"Enter the mmonth of birth (e.g., January ,Februray ): ";
    cin>>month;
    final=sign(month,date);
    cout<<"Zodiac sign : "<<final;
}
string sign(string month ,string date )
{
    string state="";
    if((month=="March" && date>="21") || (month=="April" && date<="19"))
    {
        state="Aries";
    }
    if((month=="April" && date>="20") || (month=="May" && date<="20"))
    {
        state="Taurus";
    }
    if((month=="May" && date>="21") || (month=="June" && date<="20"))
    {
        state="Gemini";
    }
    if((month=="June" && date>="21") || (month=="July" && date<="19"))
    {
        state="Cancer";
    }
    if((month=="July" && date>="23") || (month=="August" && date<="22"))
    {
        state="Leo";
    }
    if((month=="August" && date>="23") || (month=="September" && date<="22"))
    {
        state="Virgo";
    }
    if((month=="September" && date>="23") || (month=="October" && date<="22"))
    {
        state="Libra";
    }
    if((month=="October" && date>="23") || (month=="November" && date<="21"))
    {
        state="Scorpio";
    }
    if((month=="November" && date>="22") || (month=="December" && date<="21"))
    {
        state="Sagittarius";
    }
    if((month=="December" && date>="22") || (month=="January" && date<="19"))
    {
        state="Capricorn";
    }
    if((month=="Januaary" && date>="20") || (month=="Februray" && date<="18"))
    {
        state="Aquaries";
    }
    return state;
    
    
    
    
    
    
    
}