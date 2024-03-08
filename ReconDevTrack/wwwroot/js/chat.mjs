'use strict'

// Assuming the fullName is passed via a data attribute on the body tag
const fullName = document.body.getAttribute('data-fullname')

const chatApp = {
    configuration: { iceServers: [{ urls: 'stun:stun.1.google.com:19302' }] },
    peerConnection: null,
    connection: null,
    init: function () {
        this.peerConnection = new RTCPeerConnection(this.configuration)
        this.connection = new signalR.HubConnectionBuilder().withUrl('/chatHub').build()
        this.bindEvents()
        this.startConnection()
    },
    bindEvents: function () {
        const self = this

        // Start the connection
        document.getElementById('messageForm').addEventListener('submit', function (event) {
            event.preventDefault()
            const input = document.getElementById('messageInput')
            const message = input.value.trim()
            if (message.length > 0) {
                self.connection.invoke('SendMessage', fullName, message)
                    .then(() => input.value = '')
                    .catch(console.error)
            }
            input.focus()
        })

        document.getElementById('toggleInUse').addEventListener('click', this.toggleRoomState)
        document.getElementById('allowButton')?.addEventListener('click', this.allowUser)
        document.getElementById('denyButton')?.addEventListener('click', this.denyUser)
        document.getElementById('startCallButton').addEventListener('click', function () {
            chatApp.startCall()
        })

        document.getElementById('endCallButton').addEventListener('click', function () {
            chatApp.endCall()
        })

        document.getElementById('leaveChatButton').addEventListener('click', function () {
            chatApp.leaveChat()
        })

        // Add more event listeners as needed
    },
    startConnection: function () {
        this.connection.start()
            .then(() => console.log('SignalR connected'))
            .catch(console.error)

        this.connection.on('ReceiveMessage', this.handleReceivedMessage)
        this.connection.on('UpdateUserList', this.updateUserList)
        this.connection.on('RequestJoinRoom', this.requestJoinRoom)
        this.connection.on('UserLeft', this.userLeft)

        // Add more SignalR event handlers as needed
    },
    handleReceivedMessage: function (user, message) {
        const encodedUser = chatApp.encodeHTML(user)
        const encodedMessage = chatApp.encodeHTML(message)
        const li = document.createElement('li')
        li.innerHTML = `<strong>${encodedUser}</strong>: ${encodedMessage}`
        document.getElementById('messagesList').appendChild(li)
    },
    updateUserList: function (userList) {
        const dropdown = document.getElementById('usersDropdown')
        dropdown.innerHTML = '' // Clear current options

        userList.forEach(user => {
            const option = document.createElement('option')
            option.value = user
            option.textContent = user
            dropdown.appendChild(option)
        })
    },
    requestJoinRoom: function (userId) {
        document.getElementById('requestingUserId').textContent = userId
        document.getElementById('joinRequestModal').style.display = 'block' // Show the modal
    },
    userLeft: function (userId) {
        const li = document.createElement('li')
        li.innerHTML = `<em>User ${userId} has left the chat.</em>`
        document.getElementById('messagesList').appendChild(li)
    },
    encodeHTML: function (text) {
        const element = document.createElement('div')
        element.textContent = text
        return element.innerHTML
    },
    toggleRoomState: function () {
        // Implementation of toggling room state
        //    // Assuming you have the roomId stored in a variable named roomId
        //    const data = {
        //        room: roomStateId
        //    };

        //    fetch("/Chatroom/ToggleRoomState", {
        //        method: "POST",
        //        headers: {
        //            "Content-Type": "application/json"
        //        },
        //        body: JSON.stringify(data)
        //    })
        //        .then(response => response.json())
        //        .then(data => {
        //            if (data.newState) {
        //                // Change button appearance or text to indicate room is in use
        //                document.getElementById('toggleInUse').innerText = "Set Room Available";
        //            } else {
        //                // Change button appearance or text to indicate room is available
        //                document.getElementById('toggleInUse').innerText = "Set Room In Use";
        //            }
        //        })
        //        .catch(console.error);
        // }
    },
    allowUser: function () {
        const userId = document.getElementById('requestingUserId').textContent
        this.connection.invoke('RespondToJoinRequest', userId, true)
        document.getElementById('joinRequestModal').style.display = 'none' // Hide the modal
    },
    denyUser: function () {
        const userId = document.getElementById('requestingUserId').textContent
        this.connection.invoke('RespondToJoinRequest', userId, false)
        document.getElementById('joinRequestModal').style.display = 'none' // Hide the modal
    },

    // To start a call
    startCall: async function () {
        try {
            const stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: true });
            stream.getTracks().forEach(track => peerConnection.addTrack(track, stream));
            localVideo.srcObject = stream;
        } catch (err) {
            console.error("Error accessing media devices.", err);
        }
    },

    endCall: function () {
        // Stop all tracks and close the connection
        if (peerConnection) {
            peerConnection.getSenders().forEach(sender => sender.track.stop());
            peerConnection.close();
            peerConnection = new RTCPeerConnection(configuration);

            // Reset event handlers
            peerConnection.onnegotiationneeded = null;
            peerConnection.onicecandidate = null;
            peerConnection.ontrack = null;

            // Redefine the RTCPeerConnection object for future use
            peerConnection = new RTCPeerConnection(configuration);
        }

        // Reset video elements
        localVideo.srcObject = null;
        remoteVideo.srcObject = null;
    },
    // Add more functions as needed

    // Send any ice candidates to the other peer
    this.peerConnection.onicecandidate = function (event) {
        if (event.candidate) {
            connection.invoke("SendIceCandidate", selectedUser, event.candidate);
        }
    };

    // Let the "negotiationneeded" event trigger offer generation
    peerConnection.onnegotiationneeded = async function () {
        let offer = await peerConnection.createOffer();
        await peerConnection.setLocalDescription(offer);
        // Construct the object to send
        const offerToSend = {
            Type: offer.type,
            Sdp: offer.sdp
        };
        const selectedUser = document.getElementById("usersDropdown").value;
        if (selectedUser) {
            connection.invoke("SendOffer", selectedUser, offerToSend);
        }
    };

    // Show remote video stream when received
    peerConnection.ontrack = function (event) {
        remoteVideo.srcObject = event.streams[0];
    };

    // Handling the answer
    connection.on("ReceiveAnswer", (answer) => {
        const remoteAnswer = new RTCSessionDescription(answer);
        peerConnection.setRemoteDescription(remoteAnswer);
    });

    // Handling the offer
    connection.on("ReceiveOffer", async (offer, User) => {
        await peerConnection.setRemoteDescription(new RTCSessionDescription(offer));
        const answer = await peerConnection.createAnswer();
        await peerConnection.setLocalDescription(answer);

        connection.invoke("SendAnswer", User, answer);
    });

    // Handling ICE Candidate
    connection.on("ReceiveIceCandidate", (iceCandidate) => {
        peerConnection.addIceCandidate(iceCandidate);
    });

    document.addEventListener('DOMContentLoaded', function () {
        chatApp.init()
    })
