#include<iostream>
#include<windows.h>
using namespace std;
void printh(){   //definition of a function 
	cout<<R"(
                      ##       ## 
		      ##       ##
		      ##       ##
		      ########### 
                      ##       ##
                      ##       ##                  
                )" ;
               }


void printa(){
        cout<<R"(
                          ##
                        ##  ##
                       ##    ##
                      ##      ##
                     ############
                    ##          ##
                   ##            ##

            )";
	
              }


void prints(){
	cout<<R"(
                         #######
		       ##        ##
                     ##           #
                    ## 
                   ##
                  ##
                     ## ## ## ## 
                                ##
                                ##
                               ##
                   ##        ##
                      #######
                                     
               )";
		
             }



void printn(){
         cout<<R"(
                     ## #         ##
                     ##  ##       ## 
                     ##   ##      ##
                     ##    ##     ##
                     ##     ##    ##
                     ##      ##   ## 
                     ##        ## ##
                  

                )";
                          }



int main(){
          printh();             //function calling
	cout<<endl;
          printa();
          cout<<endl;
         prints();
	cout<<endl;
         prints();
	cout<<endl;
        printa();
	cout<<endl;
        printn();
	cout<<endl;

}

