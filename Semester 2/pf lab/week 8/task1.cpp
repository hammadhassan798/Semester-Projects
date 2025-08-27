#include<iostream>
using namespace std;
bool doesbrickfit(int ,int,int,int,int);
main()
{
    int height,width,depth,heightofhole,widthofhole;
    bool result;
    cout<<"Enter height of the brick : ";
    cin>>height;
    cout<<"Enter width of the brick : ";
    cin>>width;
    cout<<"Enter depth of the brick : ";
    cin>>depth;
    cout<<"Enter heigh of hole : ";
    cin>>heightofhole;
    cout<<"Enter widthofhole : ";
    cin>>widthofhole;
    result=doesbrickfit(height,depth,width,heightofhole,widthofhole);
    cout<<result;
}
bool doesbrickfit(int height,int depth,int width,int heightofhole,int widthofhole)
{
    float area=height*width;
    float areaofhole=heightofhole*widthofhole;
    if(area==areaofhole)
    {
        return true;
    }
    else
    return false;
}