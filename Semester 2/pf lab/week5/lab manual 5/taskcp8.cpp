#include<iostream>
using  namespace std;
int status(int num);            //prototype
int main()
{
    int num,result;
    cout<<"Ënter a five digit number : ";
    cin>>num;
    result=status(num);                 //calling a function
    cout<<"Sum is : "<<result<<endl;
    if(result%2==0)
    {
        cout<<"Evenish ";
    }
    if(result%2!=0)
    {
        cout<<"oddish ";
    }
   return 0;
}
int status(int num)
  {
    int sum;
    sum=0;
    sum+=num/10000;                         //extracting first digit
    num=num%10000;                          //extrating remainder 
    sum+=num/1000;
    num=num%1000;
    sum+=num/100;
    num=num%100;
    sum+=num/10;
    num=num%10;
    sum+=num;
    return sum;                                                 //return sum
  }