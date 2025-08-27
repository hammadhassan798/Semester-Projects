#include<iostream>
#include<cmath>                    //library for math functions 
using namespace std;
float power(float num1,float num2);  //protoype
int main(){                             //main function
    float num1,num2;
    float final;
    cout<<"Enter base number : ";
    cin>>num1;
    cout<<"Enter exponent : ";
    cin>>num2;
    final=power(num1,num2);                  //calling a function
    cout<<num1<<"raised to the power of "<<num2<<"is"<<final;
    

}
float power (float num1,float num2){
    
   float result=pow(num1,num2);
    return result;

}