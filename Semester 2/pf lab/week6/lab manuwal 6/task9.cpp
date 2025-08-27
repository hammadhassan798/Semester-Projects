#include<iostream>
using namespace std;
string tittle(string gender,int age);
main(){
    string gender,state;
    int age;
    cout<<"Enter your age : ";
    cin>>age;
    cout<<"Enter your gender (m/f): ";
    cin>>gender;
    state=tittle(gender,age);
    cout<<"Your personal tittle is : "<<state;
}
string tittle(string gender,int age)
{
    string caption="";
    if(gender=="m" && age>=16)
    {
        caption="Mr.";

    }
    if(gender=="m" && age<16)
    {
        caption="Master";
    }
    if(gender=="f" && age>=16)
    {
        caption="Ms.";
    }
    if(gender=="f" && age<16)
    {
        caption="Miss";

    }
    return caption;
}

