#include<iostream>
using namespace std;
bool val(int num);
main(){
    int num;
    bool result;
    cout<<"Enter three digit number : ";
    cin>>num;
    result =val(num);
    cout<<result;

}
bool val(int num)
{
    int num1;
    int num2;
    int num3;
    int sum;
    num1=num/100;
    num2=num/10;
    num2=num2%10;
    num3=num%10;
    sum=num1+num2+num3;
    if((  num % 2 == 0 && sum % 2 == 0)||(num%2 != 0 && sum%  2 != 0 ))
    {
        return 1;
    }
    else 
    {
        return 0;
    }
   
 
}