# HackerNewsApi - Documentation

## Task Analysis & Challenges

The task requires fetching best stories list from HackerNews API (>200 story IDs) and retrieving full details for each story.

**Challenges:**
1. **API Overload**: 200+ parallel calls per request
2. **Redundant Fetches**: Repeated expensive operations
3. **Performance**: ~10s cold start latency

## Solution Overview

To solve these challenges, I've implemented 2 solutions:
1. **Request throttling using SemaphoreSlim**, to limit concurrent API calls to Hacker News API, depending on MaxParallelRequests settings defined in appsettings.json. The main goal here is to prevent Hacker News API overload.
2. **Dual-level caching** with IMemoryCache for: 
   - Story ID list: 5 minutes (according to StoryIdsTtlMinutes settings) 
   - Story details: 10 minutes (according to StoryDetailsTtlMinutes settings)

IMemoryCache is a good solution for single-instance deployments. However for multiple-instance solutions Redis is recommended.

```mermaid
flowchart TD
    A[Stories Controller Request] --> B{Warm Cache?}
    B -->|NO| C[Prime Cache]
    C --> D[Throttled HN API<br/>MaxParallelRequests=10]
    C --> B
    B -->|YES| E{Story IDs<br/>Cache Valid?}
    E -->|YES| F{Story Details<br/>Cache Valid?}
    E -->|NO| G[GetBestStoryIds Throttled]
    G --> H[Cache IDs<br/>StoryIdsTtlMinutes=5min]
    H --> F
    F -->|YES| I[Return Cache]
    F -->|NO| J[GetItemAsync Throttled]
    J --> K[Cache Details<br/>StoryDetailsTtlMinutes=10min]
    K --> L[Sort + Take N]
    L --> M[Response <100ms]
    
    style J fill:#e1f5fe
    style G fill:#e1f5fe
    style C fill:#fff3e0
```

## Summary

- **Throttling solution** - decreases the loading time from ~10 s. to ~2 s. when cold start and cache is not available or valid.
- **Lazy cache solution** - next responses are fast (<100 ms.) when cache is alive.

