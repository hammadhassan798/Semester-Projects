#include<iostream>
using namespace std;
bool equal(int num1,int num2,int num3);
main(){
    int num1,num2,num3;
    bool result;
    cout<<"Enter the   first  number : ";
    cin>>num1;
    cout<<"Enter the  second  number : ";
    cin>>num2;
    cout<<"Enter the third number : ";
    cin>>num3;
    result=equal(num1,num2,num3);
    cout<<result;
}
bool equal(int num1,int num2,int num3)
{
    bool state;
    if(num1==num2 && num2==num3)
    {
        state=1;
    }
    else
    {
        state=0;
    }
    return state;
}