#include<iostream>
using namespace std;
int digitsum(int num);
int main()
{
    int num,final;
    cout<<"Enter a number :";
    cin>>num;
    final=digitsum(num);
    cout<<final;
}
int digitsum(int num)
{
    int lastnum;
    int sum=0;
    while (num>0)
    {
        lastnum=num%10;
        num=num/10;
        sum=sum+lastnum;
    }
    return sum;
    
}