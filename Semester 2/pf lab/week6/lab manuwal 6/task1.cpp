#include<iostream>
using namespace std;
bool status(int num1,int num2);
main()
{
    int num1,num2;
    bool state;
    cout<<"Enter the first number : ";
    cin>>num1;
    cout<<"Enter the second number : ";
    cin>>num2;
    state=status(num1,num2);
    cout<<state;
}
bool status(int num1,int num2)
{

    if(num1>num2)
    {
        return 1;
    }
    else
    {
        return 0;
    }
}