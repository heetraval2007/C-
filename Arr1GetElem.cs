using System;
class GetElement{
	static void Main(){
		int size=7;
		Console.WriteLine("Size of Array is: {0}",size);
		int[] arr=new int[size];
		Console.WriteLine("Enter an Element of Array:");
		for (int i=0;i<arr.Length;i++){
			//Console.Write("\t");
			arr[i]=Convert.ToInt32(Console.ReadLine());
		}
	}
}