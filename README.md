# RouteProblemResolve

## Problem

Given a weighted, directed graph and a start node, find the lowest-cost route from the start node to every other reachable node.

- A graph is represented as a collection of nodes and directed edges.
- Each edge has a non-negative numerical cost or weight.
- A route is a sequence of edges that connects the start node to a destination node.
- The route cost is the sum of the edge weights.

The goal is to determine both the minimum cost and the sequence of nodes for each destination. No route exists when a node cannot be reached from the start node.

## Solution

Use Dijkstra's algorithm:

1. Initialize the distance to the start node as `0` and all other nodes as infinity.
2. Store nodes in a priority queue ordered by their current minimum distance.
3. Remove the node with the smallest distance.
4. For each outgoing edge, calculate the candidate distance.
5. If the candidate is smaller than the recorded distance, update the distance and predecessor node.
6. Repeat until the priority queue is empty.

The predecessor information lets the result reconstruct the shortest route from the start node to any destination.

Dijkstra's algorithm requires every edge weight to be non-negative.

## Example

Consider the following directed graph:

```text
A --(4)--> B
A --(1)--> C
C --(2)--> B
C --(5)--> D
B --(1)--> D
```

Starting from `A`, the shortest routes are:

```text
A -> A       cost: 0
A -> C       cost: 1
A -> C -> B  cost: 3
A -> C -> B -> D  cost: 4
```

Although `A -> B` costs `4`, the route `A -> C -> B` costs only `3`. The route `A -> C -> B -> D` costs `4`, which is cheaper than `A -> C -> D` at `6`.

## Complexity

- Time: `O((V + E) log V)` with a priority queue
- Space: `O(V + E)`

