#include<iostream>
#include<iomanip>
using namespace std;
float volume(float height ,float width,float length,string unit);   //prototype
int main()
{
    float height,width,length;   //initialization
    string unit;
    cout<<"Enter height of the pyramid : ";
    cin>>height;
    cout<<"Enter widh of the width : ";
    cin>>width;
    cout<<"Enter length of the pyramid : ";
    cin>>length;
    cout<<"Enter desired unit of the pyramid converter : ";
    cin>>unit;
    cout<<volume(height,width,length,unit);
    return 0;
}
float volume(float height ,float width,float length,string unit) //definition
{
    float vol=((height*width*length)/3);
    if(unit=="centimeter")
    {
        cout<<fixed<<setprecision(5)<<vol<<endl;
        return vol*100;
    }
    if(unit=="kilometer")
    {
        cout<<fixed<<setprecision(5)<<vol<<endl;
        return vol/1000;
    }
    if(unit=="milimeter")
    {
        cout<<fixed<<setprecision(5)<<vol<<endl;
        return vol*1000;
    }
    if(unit=="meter")
    {
        cout<<fixed<<setprecision(5)<<vol<<endl;
        return vol;
    }
}
