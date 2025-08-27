#include<iostream>
#include<cmath>                    //library for math functions 
using namespace std;
float root(float num1);  //protoype
main(){                             //main function
    float num1;
    float result;
    cout <<"Enter a number : ";
    cin >>num1;
    result=root(num1);                                        //calling a function
    cout <<"The square root of "<<num1<<"is"<<result;
    

}
float root(float num1){
    
   float result=sqrt(num1);
    return result;

}