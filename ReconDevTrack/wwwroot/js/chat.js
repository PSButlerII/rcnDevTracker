'use strict'

const chatApp = {
  configuration: { iceServers: [{ urls: 'stun:stun.1.google.com:19302' }] },
  peerConnection: null,
  connection: new signalR.HubConnectionBuilder().withUrl('/chatHub').build(),
  userName: document.body.getAttribute('data-fullname'), // Assuming the userName is set as a data attribute on the body tag
  roomState: document.body.getAttribute('data-roomState'), // Assuming the room state is set as a data attribute on the body tag
  selectedUser: document.getElementById('usersDropdown'),
  userId: document.body.getAttribute('data-user-id'),
  room: document.body.getAttribute('data-room'),
  message: 'Hello, I am a message from the server',
  waitingRoomModel: null,
  waitingRoomUser: null,

  init: function () {
    this.peerConnection = new RTCPeerConnection(this.configuration)
    this.bindPeerConnectionEvents()
    this.bindEvents()
    this.startConnection()
    /*    this.userName2 = userModel.FullName // Directly using userModel
        this.userId2 = userModel.id // Directly using userModel
        this.room2 = roomStateModel.Room // Directly using roomStateModel
        this.roomState2 = roomStateModel // Assuming roomStateModel contains the state */
  },

  bindEvents: function () {
    document.getElementById('messageForm')?.addEventListener('submit', this.handleFormSubmit.bind(this))
    document.getElementById('toggleInUse')?.addEventListener('click', this.toggleRoomState.bind(this))
    document.getElementById('startCallButton')?.addEventListener('click', this.startCall.bind(this))
    document.getElementById('endCallButton')?.addEventListener('click', this.endCall.bind(this))
    document.getElementById('leaveChatButton')?.addEventListener('click', this.leaveChat.bind(this))
    document.getElementById('inviteSelectedUser')?.addEventListener('click', this.inviteSelectedUser.bind(this))
    document.getElementById('allowUserBtn')?.addEventListener('click', this.allowUser.bind(this))
    document.getElementById('denyUserBtn')?.addEventListener('click', this.denyUser.bind(this))

    // This binds the button to the function that sends the request to join the chat
    document.getElementById('requestToJoinBtn')?.addEventListener('click', this.requestToJoinToChat.bind(this))

    document.getElementById('leaveWaitingRoomBtn')?.addEventListener('click', this.leaveWaitingRoom.bind(this))
    // window.addEventListener('beforeunload', this.leaveChat.bind(this))
    const roomSelectionDropdown = document.getElementById('selectedRoomDropdown')
    if (roomSelectionDropdown) {
      roomSelectionDropdown.addEventListener('change', this.handleRoomSelectionChange.bind(this))
    }

    // Bind more event listeners as needed
  },

  bindPeerConnectionEvents: function () {
    this.peerConnection.onicecandidate = this.handleIceCandidate.bind(this)
    this.peerConnection.ontrack = this.handleTrack.bind(this)
    this.peerConnection.onnegotiationneeded = this.handleNegotiationNeeded.bind(this)
    // Bind other peer connection events as needed
  },

  startConnection: function () {
    this.connection.start().then(() => console.log('SignalR connected')).catch(console.error)
    this.connection.on('ReceiveMessage', this.handleReceivedMessage.bind(this))
    this.connection.on('UpdateUserList', this.updateUserList.bind(this))
    // this.connection.on('UserLeft', this.userLeft.bind(this))
    /*  this.connection.on('ReceiveOffer', this.handleOffer.bind(this))
        this.connection.on('ReceiveAnswer', this.handleAnswer.bind(this)) */
    // this.connection.on('ReceiveICE', this.handleICE.bind(this))
    this.connection.on('JoinRequest', function (roomName, roomUser) {
      console.log('Join request received for room: ' + roomName + ' from user: ' + this.userId + ' Or this other user: ' + roomUser)
      $('#requestingUserId').text(roomUser) // Update modal with requester info
      $('#joinRequestModal').modal('show') // Show modal to admin
    }.bind(this))
    this.connection.on('ReceiveNotification', function (message) {
      alert('Notification: ' + message)
    })
    this.connection.on('RefreshOrNavigate', function (data) {
      // Data contains the URL to which the user should be navigated.
      window.location.href = data.url
    })

    /* this.connection.on('ReceiveJoinResponse', this.handleJoinResponse.bind(this)) */
    // this.connection.on('UserLeaving', this.userLeft.bind(this))

    // Bind more SignalR event handlers as needed
  },

  handleFormSubmit: function (event) {
    console.log(this.userId2 + ':::  ' + this.userName2 + 'userid and full name from sctipl from the script' + this.room2 + ' room and roomstate from the ' + this.roomState2)
    event.preventDefault()
    const input = document.getElementById('messageInput')
    const message = input.value.trim()
    if (message.length > 0) {
      this.connection.invoke('SendMessage', this.userName, message)
        .then(() => input.value = '')
        .catch(console.error)
    }
    input.focus()
  },

  // Define other functions like handleReceivedMessage, updateUserList, requestJoinRoom, userLeft, etc.
  handleRoomSelectionChange: function (event) {
    const newRoom = event.target.value // Assuming the value is the room identifier

    // Update the current room in the chatApp object
    this.room = newRoom

    // Optionally leave the previous room (if applicable) and join the new room via SignalR
    // This is pseudocode; adjust based on your actual SignalR hub method names and logic
    // this.connection.invoke('LeaveRoom', previousRoom); // If you want to explicitly leave the previous room
    /*  this.connection.invoke('JoinRoom', newRoom)
          .then(() => console.log(`Joined room ${newRoom}`))
          .catch(err => console.error('Failed to join room:', err)) */

    // Update UI if needed to reflect the new room context
  },

  inviteSelectedUser: function () {
    const selectedUser = document.getElementById('usersDropdown').value
    if (selectedUser) {
      // Assuming you have a method on the server to handle invitations
      this.connection.invoke('SendOffer', selectedUser)
    }
  },

  startCall: async function () {
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ video: true, audio: true })
      stream.getTracks().forEach(track => this.peerConnection.addTrack(track, stream))
      document.getElementById('localVideo').srcObject = stream
    } catch (err) {
      console.error('Error accessing media devices.', err)
    }
  },

  endCall: function () {
    if (this.peerConnection) {
      this.peerConnection.getSenders().forEach(sender => sender.track.stop())
      this.peerConnection.close()
      this.peerConnection = new RTCPeerConnection(this.configuration)
      this.bindPeerConnectionEvents() // Re-bind the peer connection events to the new instance

      // Reset video elements
      document.getElementById('localVideo').srcObject = null
      document.getElementById('remoteVideo').srcObject = null
    }
  },

  allowUser: function () {
    const userId = document.getElementById('requestingUserId').textContent
    console.log('Allowing user: ' + userId)
    // console.log('userid from the waiting room: ' + this.waitingRoomUser.$values[0].user.id)
    this.connection.invoke('RespondToJoinRequest', userId, true)
    // document.getElementById('joinRequestModal').style.display = 'none'
    $('#joinRequestModal').modal('hide') // Hide the modal
    // Call ChatroomController's AcceptUserAsync method

    $.post('/Chatroom/AcceptUser', { userId, room: this.room }).catch(function (err) {
      return console.error(err.toString())
    })
  },

  denyUser: function () {
    const userId = document.getElementById('requestingUserId').textContent
    this.connection.invoke('RespondToJoinRequest', userId, false)
    document.getElementById('joinRequestModal').style.display = 'none' // Hide the modal
  },

  leaveChat: function () {
    this.connection.invoke('UserLeaving', this.userId)

    // If there's an active call, end it
    this.endCall()

    // Use jQuery to send a POST request
    $.post('/Chatroom/LeaveRoom', { userId: this.userId, room: this.room })
      .done(function () {
        console.log('Successfully left the room')
        // Optionally, redirect to another page
      })
      .fail(function () {
        console.error('Failed to leave the room')
      })
    window.location.href = '/Chatroom/RoomSelection'
  },

  leaveWaitingRoom: function (userId) {
    // Access waitingRoomData from the global scope
    //  const waitingRoom = window.waitingRoomData || [] // Fallback to an empty array if undefined

    const waitingRoom = Array.isArray(window.waitingRoomData) ? window.waitingRoomData : []

    alert('::::::::::::::::::::::::::::::::::::::::::::::Leaving Waiting Room:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::  ')
    console.log(typeof window.waitingRoomData, Array.isArray(window.waitingRoomData), window.waitingRoomData)

    const index = waitingRoom.findIndex(x => x.User.Id === userId)
    if (index !== -1) { // Ensure an item was found
      waitingRoom.splice(index, 1)
      console.log(waitingRoom)
      this.connection.invoke('RemoveFromWaiting', userId).catch(function (err) {
        return console.error(err.toString())
      })
    }
    window.location.href = '/Chatroom/RoomSelection'
  },

  updateWaitingRoomModel: function (data) {
    this.waitingRoomModel = data // Assuming 'data' is the new model data
    this.waitingRoomUser = data.$values[0].user.id
    // Any other logic to handle the update
  },

  updateUserList: function (users) {
    const usersDropdown = document.getElementById('usersDropdown')
    usersDropdown.innerHTML = ''
    users.forEach(user => {
      const option = document.createElement('option')
      option.value = user
      option.textContent = user
      usersDropdown.appendChild(option)
    })
  },

  requestToJoinToChat: function (userId) {
    const waitingRoom = window.waitingRoomData || [] // Fallback to an empty array if undefined
    this.updateWaitingRoomModel(waitingRoom)
    console.log('if viewable, this is the waiting room model: ' + this.waitingRoomModel + ' and this is the user in the waiting room: ' + this.waitingRoomUser)
    // get the room name from the waiting room object
    const room = waitingRoom.$values[0].room
    const roomUser = waitingRoom.$values[0].user.id
    const message = userId + ' ::: ' + ' has requested to join the room (from Js document request Method) and the other user is : ' + roomUser
    alert(message)

    // This is the method that sends the request to join the chat to the server
    this.connection.invoke('JoinRequest', room, roomUser).then(function () {
      // alert('Notification: ' + message)
      console.log('Request sent to owner')
    })
      .catch(function (err) {
        console.error('Error message: ' + err.message) // Logs the detailed message
        if (err.stack) {
          console.error('Stack trace: ' + err.stack) // Logs stack trace if available
        }
      })
    // this.handleJoinRequest(userId, room)
    // Perhaps I should open the Modal here. I'm not sure if this is the right place to do it
    // ,but it's the only place I can think of right now.

    // Open the modal here
    /*    $('#requestingUserId').text(userId) // Assuming userId is enough for the owner to recognize the requester
            $('#joinRequestModal').modal('show') */

    // Opening the modal here, causes the modal to open on the requester's side, not the owner's side.
    // While I'm glad to finally see the Modal, I  need to find a way to open it on the owner's side.
  },

  toggleRoomState: function () {
    // Assuming you have the roomId stored in a variable named roomId
    const data = {
      room: this.roomState.RoomStateId
    }

    fetch('/Chatroom/ToggleRoomState', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(data)
    })
      .then(response => response.json())
      .then(data => {
        if (data.newState) {
          // Change button appearance or text to indicate room is in use
          document.getElementById('toggleInUse').innerText = 'Set Room Available'
        } else {
          // Change button appearance or text to indicate room is available
          document.getElementById('toggleInUse').innerText = 'Set Room In Use'
        }
      })
      .catch(console.error)
  },

  handleIceCandidate: function (event) {
    if (event.candidate) {
      // Send the ice candidate to the server
      console.log('Sending ICE candidate', event.candidate)
    }
  },

  handleTrack: function (event) {
    document.getElementById('remoteVideo').srcObject = event.streams[0]
  },

  handleNegotiationNeeded: async function () {
    const offer = await this.peerConnection.createOffer()
    await this.peerConnection.setLocalDescription(offer)
    // Send the offer to the server
    console.log('Sending offer', offer)
  },

  handleReceivedMessage: function (user, message) {
    const li = document.createElement('li')
    li.textContent = `${user}: ${message}`
    document.getElementById('messagesList').appendChild(li)
  },

  handleJoinResponse: function () { console.log('mew') },

  handleJoinRequest: function (userId, room) {
    // Show modal with user's details
    // document.getElementById('requestingUserId').textContent = userId
    // Assuming you're using jQuery to handle the modal
    // $('#requestingUserId').text(userId) // Assuming userId is enough for the owner to recognize the requester
    // $('#joinRequestModal').modal('show')
    // get the session owner from the rooomState object
    const waitingRoom = window.waitingRoomData || [] // Fallback to an empty array if undefined
    // get the room name from the waiting room object
    const roomName = waitingRoom.$values[0].room
    const sessionOwner = waitingRoom.$values[0].roomState.sessionOwnerId
    const waitingRoomUser = waitingRoom.$values[0].user.userName
    /*  if (sessionOwner !== userId) {
      // Open the modal here
      $('#requestingUserId').text(userId) // Assuming userId is enough for the owner to recognize the requester
      $('#joinRequestModal').modal('show')
    } */
    // invoke JoinRequest on the server
    this.connection.invoke('JoinRequest', sessionOwner, roomName).then(function () {
      console.log('Request sent to owner')
    })
      .catch(function (err) {
        console.error('Error message: ' + err.message) // Logs the detailed message
        if (err.stack) {
          console.error('Stack trace: ' + err.stack) // Logs stack trace if available
        }
      })

    $('#requestingUserId').text(waitingRoomUser) // Assuming userId is enough for the owner to recognize the requester
    $('#joinRequestModal').modal('show')
  }
}

// Define other necessary functions based on the functionality you need

document.addEventListener('DOMContentLoaded', chatApp.init.bind(chatApp))
