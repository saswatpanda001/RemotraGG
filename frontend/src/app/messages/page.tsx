"use client";

import { useState } from "react";
import {
  Search,
  Send,
  Paperclip,
  MoreVertical,
  Info,
  Check,
  CheckCheck,
  Image as ImageIcon,
  MessageCircle,
} from "lucide-react";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Badge } from "@/components/ui/badge";
import { ScrollArea } from "@/components/ui/scroll-area";

const conversations = [
  {
    id: 1,
    user: { name: "TopUpKing", online: true, verified: true },
    lastMessage: "Your diamonds have been delivered!",
    time: "2 min ago",
    unread: 2,
    orderId: "ORD-001",
  },
  {
    id: 2,
    user: { name: "GameVault", online: false, verified: true },
    lastMessage: "Please provide your account details",
    time: "1 hour ago",
    unread: 0,
    orderId: "ORD-002",
  },
  {
    id: 3,
    user: { name: "ProBooster", online: true, verified: false },
    lastMessage: "Rank boost in progress, will update you soon",
    time: "3 hours ago",
    unread: 0,
    orderId: "ORD-004",
  },
  {
    id: 4,
    user: { name: "MLShop", online: false, verified: false },
    lastMessage: "Thank you for your purchase!",
    time: "1 day ago",
    unread: 0,
    orderId: "ORD-003",
  },
];

const messages = [
  { id: 1, sender: "them", content: "Hi! I see you purchased the 5000 Diamonds pack", time: "10:30 AM", read: true },
  { id: 2, sender: "me", content: "Yes, here's my User ID: 123456789 and Server ID: 1234", time: "10:31 AM", read: true },
  { id: 3, sender: "them", content: "Got it! Processing your order now...", time: "10:32 AM", read: true },
  { id: 4, sender: "them", content: "Your diamonds have been delivered! Please check your account and confirm receipt.", time: "10:35 AM", read: true },
  { id: 5, sender: "me", content: "Received! Thank you so much for the fast delivery!", time: "10:36 AM", read: true },
  { id: 6, sender: "them", content: "You're welcome! Please leave a review if you're satisfied with the service 😊", time: "10:37 AM", read: false },
];

export default function MessagesPage() {
  const [selectedConversation, setSelectedConversation] = useState(conversations[0]);
  const [newMessage, setNewMessage] = useState("");
  const [searchQuery, setSearchQuery] = useState("");

  const filteredConversations = conversations.filter(conv =>
    conv.user.name.toLowerCase().includes(searchQuery.toLowerCase())
  );

  const handleSendMessage = () => {
    if (newMessage.trim()) {
      setNewMessage("");
    }
  };

  return (
    <div className="h-[calc(100vh-4rem)] flex relative">
      {/* Background */}
      <div className="fixed inset-0 -z-10">
        <div className="absolute inset-0 bg-gradient-to-br from-background via-background to-primary/5" />
        <div className="absolute inset-0 grid-overlay opacity-30" />
      </div>

      {/* Conversations List */}
      <div className="w-80 border-r border-border/50 flex flex-col bg-card/30 backdrop-blur-sm">
        <div className="p-4 border-b border-border/50">
          <div className="flex items-center gap-2 mb-4">
            <MessageCircle className="h-5 w-5 text-primary" />
            <h1 className="text-xl font-bold gradient-text">Messages</h1>
          </div>
          <div className="relative">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input
              placeholder="Search conversations..."
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="pl-10 bg-card/50 border-border/50"
            />
          </div>
        </div>
        <ScrollArea className="flex-1">
          {filteredConversations.map((conv) => (
            <button
              key={conv.id}
              onClick={() => setSelectedConversation(conv)}
              className={`w-full p-4 flex items-start gap-3 hover:bg-muted/30 transition-colors text-left border-b border-border/30 ${
                selectedConversation.id === conv.id ? "bg-primary/10 border-l-2 border-l-primary" : ""
              }`}
            >
              <div className="relative">
                <Avatar className="h-12 w-12 border border-primary/20">
                  <AvatarFallback className="bg-primary/20 text-primary">{conv.user.name.slice(0, 2).toUpperCase()}</AvatarFallback>
                </Avatar>
                {conv.user.online && (
                  <span className="absolute bottom-0 right-0 h-3 w-3 rounded-full bg-green-500 border-2 border-background" />
                )}
              </div>
              <div className="flex-1 min-w-0">
                <div className="flex items-center justify-between">
                  <span className="font-medium truncate">{conv.user.name}</span>
                  <span className="text-xs text-muted-foreground">{conv.time}</span>
                </div>
                <p className="text-sm text-muted-foreground truncate">{conv.lastMessage}</p>
                <p className="text-xs text-primary mt-1">{conv.orderId}</p>
              </div>
              {conv.unread > 0 && (
                <Badge className="bg-primary glow-pink">{conv.unread}</Badge>
              )}
            </button>
          ))}
        </ScrollArea>
      </div>

      {/* Chat Area */}
      <div className="flex-1 flex flex-col bg-background/50">
        {/* Chat Header */}
        <div className="h-16 border-b border-border/50 flex items-center justify-between px-4 bg-card/30 backdrop-blur-sm">
          <div className="flex items-center gap-3">
            <Avatar className="h-10 w-10 border border-primary/20">
              <AvatarFallback className="bg-primary/20 text-primary">{selectedConversation.user.name.slice(0, 2).toUpperCase()}</AvatarFallback>
            </Avatar>
            <div>
              <div className="flex items-center gap-2">
                <span className="font-medium">{selectedConversation.user.name}</span>
                {selectedConversation.user.verified && (
                  <Badge variant="secondary" className="text-xs bg-accent/20 text-accent border border-accent/30">Verified</Badge>
                )}
              </div>
              <p className="text-xs text-muted-foreground">
                {selectedConversation.user.online ? (
                  <span className="text-green-400">Online</span>
                ) : (
                  "Last seen recently"
                )}
              </p>
            </div>
          </div>
          <div className="flex items-center gap-2">
            <Button variant="ghost" size="icon" className="hover:bg-primary/10">
              <Info className="h-5 w-5" />
            </Button>
            <Button variant="ghost" size="icon" className="hover:bg-primary/10">
              <MoreVertical className="h-5 w-5" />
            </Button>
          </div>
        </div>

        {/* Order Info Banner */}
        <div className="px-4 py-2 bg-primary/10 border-b border-primary/20 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <span className="text-sm text-muted-foreground">Order:</span>
            <Badge variant="outline" className="border-primary/30 text-primary">{selectedConversation.orderId}</Badge>
          </div>
          <Button variant="ghost" size="sm" className="hover:text-primary">View Order Details</Button>
        </div>

        {/* Messages */}
        <ScrollArea className="flex-1 p-4">
          <div className="space-y-4">
            {messages.map((msg) => (
              <div
                key={msg.id}
                className={`flex ${msg.sender === "me" ? "justify-end" : "justify-start"}`}
              >
                <div
                  className={`max-w-[70%] rounded-2xl px-4 py-2 ${
                    msg.sender === "me"
                      ? "bg-primary text-primary-foreground rounded-br-md"
                      : "bg-card/80 border border-border/50 rounded-bl-md"
                  }`}
                >
                  <p className="text-sm">{msg.content}</p>
                  <div className={`flex items-center justify-end gap-1 mt-1 ${
                    msg.sender === "me" ? "text-primary-foreground/70" : "text-muted-foreground"
                  }`}>
                    <span className="text-xs">{msg.time}</span>
                    {msg.sender === "me" && (
                      msg.read ? <CheckCheck className="h-3 w-3" /> : <Check className="h-3 w-3" />
                    )}
                  </div>
                </div>
              </div>
            ))}
          </div>
        </ScrollArea>

        {/* Input Area */}
        <div className="p-4 border-t border-border/50 bg-card/30 backdrop-blur-sm">
          <div className="flex items-center gap-2">
            <Button variant="ghost" size="icon" className="hover:bg-primary/10">
              <Paperclip className="h-5 w-5" />
            </Button>
            <Button variant="ghost" size="icon" className="hover:bg-primary/10">
              <ImageIcon className="h-5 w-5" />
            </Button>
            <Input
              placeholder="Type a message..."
              value={newMessage}
              onChange={(e) => setNewMessage(e.target.value)}
              onKeyDown={(e) => e.key === "Enter" && handleSendMessage()}
              className="flex-1 bg-card/50 border-border/50"
            />
            <Button onClick={handleSendMessage} disabled={!newMessage.trim()} className="glow-pink">
              <Send className="h-4 w-4" />
            </Button>
          </div>
        </div>
      </div>
    </div>
  );
}
