def length(num):
    count=0
    if num == 0:
        count =  1
        return count
    else:
        while (num != 0):
            count=count+1
            num = num // 10

    return count  
 
num=int(input("Enter number : "))
result = length(num)
print("The length of number is " , result)
    