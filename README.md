# prog7312-2026-poe-summative-exam-oockcuan
---
## Youtube Demo Video
https://youtu.be/IyHGPBkUaRs
---
## Smart-X IoT

This Solution works as an IoT sensor/device manager. It allows IoT sensor registration and tracking for seeded sensor data. 
It allows the user to detect and predict issues with sensors, register various types of sensors and has real time visualisation, both graphs and text, for sensor data. It makes use of a WPF for the front end and A web API for the backend as well as firebase API authentication 
The System allows mesh network visualisation between different sensors and calculates optimal paths (breadth first search) between them ad well as finds all reachable nodes (depth first search) and allows searching through telemetry data with binary search tree and calculations for minimum spanning tree

---
## Authentication
The application uses Firebase Authentication (Email/Password)

*   **Email:** `test@smartx.com`
*   **Password:** `Pass123Test!`
---
## Prerequisites

Before running this application, ensure you have the following installed:
*   Visual Studio 2022 (with the ".NET desktop development" and "ASP.NET and web development" workloads).
*   .NET SDK (Version 8.0 or 9.0).
*   Note: The SQLite database and all dependencies will be automatically configured on the first run.
---

## How to Run the Application

Important: The Web API must be running before you launch the WPF desktop application.

### Step 1: Start the Web API
1. Open the solution (.sln) in Visual Studio.
2. In the Solution Explorer, right-click on the SmartX.Api project and select Set as Startup Project.
3. Press F5 to run the API.
4. A browser window will open with Swagger UI (typically at http://localhost:5018/swagger). Leave this running in the background. 
5. Note: On the first run, the API will create a local SQLite database, seed it with sample sensors, and start the background Telemetry Processor and Simulation services.

### Step 2: Start the WPF Dashboard
1. Keep the API running.
2. In the Solution Explorer, right-click on the SmartX.Dashboard project.
3. Select Debug > Start New Instance.
4. The login window will appear.

### Step 3: Login
Use the following pre-configured Firebase credentials to access the dashboard:
*   **Email:** `test@smartx.com`
*   **Password:** `Pass123Test!`

---

## Features (How to navigate through fearures)
### Part 1: Sensor data ingestion and telemetry
This section focuses on registering devices and visualising incoming telemetry data.

1.  Register a Sensor:
    *   Click on the Part 1 block.
    *   Click "+ Register Sensor".
    *   Enter a MAC Address (e.g., AA:BB:CC:11:22:33). Note that client-side regex validation prevents incorrect formats.
    *   Select a Facility, Zone, and Sub-Zone from the dropdowns. This builds the hierarchical deployment tree.
    *   Optional: Click Browse to attach a configuration file or image to the sensor. 
    *   Click Save Sensor.
2.  Bulk Upload:
    *   For this feature Devices.txt is added to the github repo to showcase this
    *   Click "Bulk Upload". Select a .txt file formatted like this (MAC, Location, Category):
        AA:BB:CC:00:00:01,Sub-Zone A -> Zone 1 -> Facility A,Environmental
        AA:BB:CC:00:00:02,Zone 2 -> Facility B,Power Consumption
    *   The system will parse the file and instantly populate the list.
3.  Live Telemetry Graph:
    *   Select a sensor from the left list. The right panel will display its details.
    *   The Live Timeline Graph will draw a line representing the telemetry values arriving every 2 seconds from the background simulator.
    *   The Live Telemetry Feed below it shows the raw JSON payloads.
### Part 2: Command stream and predictive insights

1.  Command Stream:
    *   Go back to the Main Menu and click on Part 2.
    *   Select a sensor from the left panel.
    *   Click "Trigger Pump". This pushes a command onto the Stack. If you return to Part 1, you will see that sensor's moisture levels begin to rise on the graph.
    *   Click "Undo Last Cmd". This pops the command off the stack, reverting the pump state.
2.  Logging Alerts (PriorityQueue and HashSet):
    *   Click "Log Alert" on a sensor. This forces a critical moisture drop.
    *   The sensor goes offline (red dot), and its ID is added to a HashSet to prevent duplicate processing.
    *   If you click "Log Alert" multiple times, power the sensor on, and log it again, the sensor will be flagged as a Faulty Device.
3.  Predictive Insights:
    *   Look at the right-hand panel. It analyzes your behavior.
    *   Filter by "Power" or "Environmental" twice. A Frequent Activity Pattern will appear.
    *   Trigger pumps on two different sensors in the same Facility. A Multiple Pumps Triggered warning will appear.

 ### Part 3: Network Topology and Mesh Routing
This section visualises the mesh network and demonstrates graph traversal algorithms

1.  Mesh Visualization:
    *   Go back to the Main Menu and click on Part 3.
    *   Click "Refresh Mesh". The sensors are visualised as nodes, grouped by their Facility. The lines between them are weighted edges (representing signal strength/distance).
2.  Self-Healing Routing (BFS):
    *   Select a Start Node and a Target Node from the dropdowns.
    *   Click "BFS Path". The shortest path (fewest hops) will highlight in green.
    *   Demo Self-Healing: Go to Part 2, take a sensor offline (Log Alert). Return to Part 3, and run BFS again. The path will route around the dead node.
3.  Connectivity Checks (DFS):
    *   Select a Start Node and click "DFS Reachable". 
    *   The algorithm recursively dives through the network, highlighting all connected nodes in green. If a cluster is physically isolated (e.g., Facility C's bridge node is offline), those nodes will remain purple, proving network partitioning.
4.  Optimal Routing (Prim MST):
    *   Select a Start Node and click "Prim MST".
    *   The Minimum Spanning Tree will highlight only the most power-efficient edges required to connect the entire network without any loops.
5.  Historical Queries (Binary Search Tree):
    *   Click on the Historical Queries tab.
    *   Select a specific Date and Time range.
    *   Click Search Tree. The API uses a custom Binary Search Tree to instantly retrieve only the telemetry records within that timeframe, rather than iterating through the entire database.

---

## References
All references and AI declaration can be found in the Doc submitted on ARC