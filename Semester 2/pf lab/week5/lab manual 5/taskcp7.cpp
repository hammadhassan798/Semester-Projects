#include<iostream>
using namespace std;
bool sym(int );
int main()
{
    int num;
    cout<<"Enter a number : ";
    cin>>num;
    bool result =sym(num);
    if (result==true)
    {
        cout<<"Number is symetric ";
    }
    if (result==false)
    {
        cout<<"Number is  not symetric ";
    }


}
bool sym(int num)
{
    int a=0;
    a=num%10;
    int b=0;
    b=num/100;
    if(a==b)
    {
        return true;
    }
    if(a!=b)
    {
        return false;
    }
}