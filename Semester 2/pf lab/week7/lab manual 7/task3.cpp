#include<iostream>
using namespace std;
int totaldigit(int num);
main()
{
    int num;
    int final;
    cout<<"Enter number : ";
    cin>>num;
    final=totaldigit(num);
    cout<<final;
}
int totaldigit(int num)
{
    int digit=0; 
    if(num==0)
    {
        return 1;
    }
    if(num<0)
    {
        num=num*(-1);
    }
   while(num>0)
   {
    num=num/10;
    digit++;
   }

   return digit;
    
}