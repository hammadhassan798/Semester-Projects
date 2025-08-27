#include<iostream>
using namespace std;
float perimeter(int num,string shape);
main(){
    int num;
    string shape;
    float result;
    cout<<"Enter the shape (s for square ,c for circle ,h for hexagone ,t for triangle )" ;
    cin>>shape;
    cout<<"Enter the value : ";
    cin>>num;
    result=perimeter(num,shape);
    cout<<"The perimetr is : "<<result;
}
float perimeter(int num,string shape)
{
    float peri=0;
    if(shape=="s")
    {
        peri=4*num;

    }
    if(shape=="c")
    {
        peri=(6.28)*num;
    }
    if(shape=="t")
    {
        peri=3*num;
    }
    if(shape=="h")
    {
        peri=6*num;
    }
    return peri;
}