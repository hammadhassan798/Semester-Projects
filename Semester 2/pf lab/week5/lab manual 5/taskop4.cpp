#include<iostream>
#include<cmath>                    //library for math functions 
using namespace std;
  float height(float dist,float ang);//protoype
  int main()
{
    float angle,distance;
    float result;
    cout<<"Enter the distance from the base of the tree : ";
    cin>>distance;
    cout<<"Enter the angle of elavation : ";
    cin>>angle;
    result=height(distance,angle);                            //calling a function
    cout<<"The height of a tree is : "<<result;
}
float height(float dist,float ang)
{
    float heigh;
    float rad;
    float finradian;
    rad=57.2958;
    finradian=ang/rad;
    heigh=(tan(finradian))*dist;             //use builtin function

    
    return heigh;
}