#include <stdio.h>
#include <stdlib.h>

int main(void) {
    int *data = malloc(5 * sizeof(int));

    if (data == NULL) {
        perror("malloc");
        return 1;
    }

    // Initialize all elements
    data[0] = 10;
    data[1] = 20;
    data[2] = 30;
    data[3] = 40;
    data[4] = 50;

    // Safe read
    int result = data[3];

    printf("Result: %d\n", result);

    free(data);
    return 0;
}

