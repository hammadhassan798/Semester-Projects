#include<iostream>
using namespace std;
int findGreatest(int num1,int num2,int num3);
main()
{
    int num1,num2,num3;
    int large;
    cout<<"Enter the first number : ";
    cin>>num1;
     cout<<"Enter the second number : ";
     cin>>num2;
    cout<<"Enter the third number : ";
    cin>>num3;
    large=findGreatest(num1,num2,num3);
    cout<<"The greatest number among "<<num1<<" , "<<num2<<" , "<<num3 <<" is : "<<large;

}
int findGreatest(int num1,int num2,int num3)
{
    int greatest=0;
    if(num1>num2 && num1>num3)
    {
        greatest=num1;
    }
    if(num2>num1 && num2>num3)
    {
        greatest=num2;
    }
    else
    {
        greatest=num3;
    }
    return greatest;
}