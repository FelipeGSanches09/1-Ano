#include <stdio.h>
#include <stdlib.h>

int main(int argc, char *argv[]) {
	int A[6], cont, soma;
	
	A[0] = 1;
	A[1] = 0;
	A[2] = 5;
	A[3] = -2;
	A[4] = -5;
	A[5] = 7;
	
	soma = A[0] + A[1] + A[5];
	
	A[4] = 100;
	
	for (cont=0; cont<=5; cont++){
		printf ("Conjunto A %d\n", A[cont]);
		
	}		
	return 0;
}
